using Microsoft.AspNet.Identity.Owin;

using Microsoft.Owin.Security;
using Microsoft.AspNet.Identity;

using CustomerManagementSystem.Web.Models;

namespace CustomerManagementSystem.Web.Infrastructure
{
    public class ApplicationSignInManager:SignInManager<ApplicationUser, string>
    {
        public ApplicationSignInManager(UserManager<ApplicationUser, string> userManager, IAuthenticationManager authenticationManager)
            : base(userManager, authenticationManager)
        {
        }
      
    }

}