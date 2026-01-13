using FrontGeyindirme.ViewModels.Authentication;
using Microsoft.AspNetCore.Identity;

namespace FrontGeyindirme.Services.Interfaces
{
    public interface IAuthenticationService
    {
        Task<IdentityResult> RegisterAsync(RegisterVM model);
        Task<SignInResult> LoginAsync(LoginVM model);
    }
}
