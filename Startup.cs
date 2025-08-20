using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.Owin;
using Owin;
using System;
using System.Linq;
using WebApplication6.Models;

[assembly: OwinStartupAttribute(typeof(WebApplication6.Startup))]
namespace WebApplication6
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
            PopulateUserAndRoles();
        }

        private void PopulateUserAndRoles()
        {
            using (var db = new ApplicationDbContext())
            {
                var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(db));
                var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db));

                // Ensure Admin Role Exists
                if (!roleManager.RoleExists(MyConstants.RoleAdmin))
                {
                    roleManager.Create(new IdentityRole(MyConstants.RoleAdmin));
                }

                // Ensure User Role Exists
                if (!roleManager.RoleExists(MyConstants.RoleUser))
                {
                    roleManager.Create(new IdentityRole(MyConstants.RoleUser));
                }

                // Ensure admin user exists
                if (userManager.FindByName("appadmin") == null)
                {
                    var adminUser = new ApplicationUser
                    {
                        Email = "admin@gmail.com",
                        UserName = "appadmin"
                    };

                    var result = userManager.Create(adminUser, "Admin@123");
                    if (result.Succeeded)
                    {
                        userManager.AddToRole(adminUser.Id, MyConstants.RoleAdmin);
                    }
                }

                db.SaveChanges();
            }
        }
    }
}
