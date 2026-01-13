using FrontGeyindirme.Models;
using FrontGeyindirme.Services.Interfaces;
using FrontGeyindirme.ViewModels.Authentication;
using Microsoft.AspNetCore.Identity;

namespace FrontGeyindirme.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public AuthenticationService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }
        public async Task<SignInResult> LoginAsync(LoginVM model)
        {
            var user = await _userManager.FindByEmailAsync(model.EmailOrUsername) ?? 
                       await _userManager.FindByNameAsync(model.EmailOrUsername);
            if (user == null)
            {
                return SignInResult.Failed;
            }
            return await _signInManager.PasswordSignInAsync(user, model.Password, false, false);
        }

        public async Task<IdentityResult> RegisterAsync(RegisterVM model)
        {
            var username = model.Email.Split('@')[0];
            var existingUser = await _userManager.FindByNameAsync(username);
            if (existingUser != null)
            {
                var error = IdentityResult.Failed(new IdentityError
                {
                    Code = "UsernameTaken",
                    Description = "This username is already taken. Please try another."
                });
                return error;
            }
            var user = new AppUser
           {
               UserName = username,
               Email = model.Email,
               FullName = model.FullName
           };
           var result =  await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    Console.WriteLine(error.Description);
                }
            }
            return result;
        }
    }
}
