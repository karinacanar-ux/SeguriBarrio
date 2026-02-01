// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

// ✅ NUEVO
using Microsoft.EntityFrameworkCore;
using SeguriBarrio.Data;
using SeguriBarrio.Models;

namespace SeguriBarrio.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IUserStore<IdentityUser> _userStore;
        private readonly IUserEmailStore<IdentityUser> _emailStore;
        private readonly ILogger<RegisterModel> _logger;

        // ✅ NUEVO: para insertar en tabla Usuario (vecinos)
        private readonly SeguriBarrioContext _seguriContext;

        public RegisterModel(
            UserManager<IdentityUser> userManager,
            IUserStore<IdentityUser> userStore,
            SignInManager<IdentityUser> signInManager,
            ILogger<RegisterModel> logger,

            // ✅ NUEVO
            SeguriBarrioContext seguriContext)
        {
            _userManager = userManager;
            _userStore = userStore;
            _emailStore = GetEmailStore();
            _signInManager = signInManager;
            _logger = logger;

            // ✅ NUEVO
            _seguriContext = seguriContext;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string ReturnUrl { get; set; } = string.Empty;

        public IList<AuthenticationScheme> ExternalLogins { get; set; } = new List<AuthenticationScheme>();

        public class InputModel
        {
            [Required]
            [Display(Name = "Nombre completo")]
            public string Nombre { get; set; } = string.Empty;

            [Required]
            [Phone]
            [Display(Name = "Teléfono")]
            public string Telefono { get; set; } = string.Empty;

            [Required]
            [Display(Name = "Rol")]
            public string Rol { get; set; } = "Vecino";

            [Required]
            [EmailAddress]
            [Display(Name = "Correo electrónico")]
            public string Email { get; set; } = string.Empty;

            [Required]
            [StringLength(100, ErrorMessage = "La {0} debe tener al menos {2} y máximo {1} caracteres.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Contraseña")]
            public string Password { get; set; } = string.Empty;

            [DataType(DataType.Password)]
            [Display(Name = "Confirmar contraseña")]
            [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            if (!ModelState.IsValid)
                return Page();

            // ✅ Crear usuario Identity
            var user = new IdentityUser
            {
                UserName = Input.Email,
                Email = Input.Email,
                PhoneNumber = Input.Telefono
            };

            await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
            await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);

            var result = await _userManager.CreateAsync(user, Input.Password);

            if (result.Succeeded)
            {
                _logger.LogInformation("Usuario creó una nueva cuenta con contraseña.");

                // ✅ Claims personalizados
                await _userManager.AddClaimAsync(user, new Claim("Nombre", Input.Nombre));
                await _userManager.AddClaimAsync(user, new Claim("Telefono", Input.Telefono));

                // ✅ Asignar rol seleccionado
                await _userManager.AddToRoleAsync(user, Input.Rol);

                // ✅ NUEVO: Crear registro en tabla Usuario (vecino) para SeguriBarrioContext
                // Reglas:
                // - No crear duplicado si ya existe por Email
                // - Usar BarrioId = 1 SOLO si existe, si no existe mostramos error claro

                var existeUsuario = await _seguriContext.Usuario.AnyAsync(u => u.Email == Input.Email);

                if (!existeUsuario)
                {
                    // Validar que exista BarrioId = 1
                    var barrioDefaultExiste = await _seguriContext.Barrio.AnyAsync(b => b.BarrioId == 1);

                    if (!barrioDefaultExiste)
                    {
                        // Revertimos el usuario Identity para no dejar cuenta huérfana (opcional pro)
                        await _userManager.DeleteAsync(user);

                        ModelState.AddModelError(string.Empty,
                            "No existe un barrio con BarrioId = 1. Cree un barrio primero (por ejemplo: 'Barrio Central') y luego intente registrar de nuevo.");
                        return Page();
                    }

                    var vecino = new Usuario
                    {
                        Nombre = Input.Nombre,
                        Apellido = ".",              // ✅ No lo pides en registro; ponemos un valor mínimo
                        Telefono = Input.Telefono,
                        Email = Input.Email,
                        BarrioId = 1
                    };

                    _seguriContext.Usuario.Add(vecino);
                    await _seguriContext.SaveChangesAsync();
                }

                // ✅ Login
                await _signInManager.SignInAsync(user, isPersistent: false);
                return LocalRedirect(returnUrl);
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return Page();
        }

        private IUserEmailStore<IdentityUser> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("El UI por defecto requiere un UserStore con soporte de email.");
            }
            return (IUserEmailStore<IdentityUser>)_userStore;
        }
    }
}
