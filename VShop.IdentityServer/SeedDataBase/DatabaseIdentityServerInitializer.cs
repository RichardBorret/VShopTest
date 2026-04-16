using Duende.IdentityModel;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using VShop.IdentityServer.Configuration;
using VShop.IdentityServer.Data;

namespace VShop.IdentityServer.SeedDataBase
{
    public class DatabaseIdentityServerInitializer : IDatabaseSeedInitializer
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public DatabaseIdentityServerInitializer(UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public void InitializeRoles()
        {
            // se o perfil admin nao existir ele entao cria o perfil
            if (!_roleManager.RoleExistsAsync(IdentityConfiguration.Admin).Result)
            {
                // cria perfil do admin
                IdentityRole roleAdmin = new IdentityRole();
                roleAdmin.Name = IdentityConfiguration.Admin;
                roleAdmin.NormalizedName = IdentityConfiguration.Admin.ToUpper();
                _roleManager.CreateAsync(roleAdmin);
            }

            //se o perfil client nao existir ele cria
            if (!_roleManager.RoleExistsAsync(IdentityConfiguration.Client).Result)
            {
                //cria o perfil do client
                IdentityRole roleClient = new IdentityRole();
                roleClient.Name = IdentityConfiguration.Client;
                roleClient.NormalizedName = IdentityConfiguration.Client.ToUpper();
                _roleManager.CreateAsync(roleClient);

            }

        }

        public void InitializeUsers()
        {
            //se o user admin nao existir ele cria
            if (_userManager.FindByEmailAsync("admin1@gmail.com").Result == null)
            {
                //define dados user admin
                ApplicationUser admin = new ApplicationUser()
                {
                    UserName = "admin",
                    NormalizedUserName = "ADMIN1",
                    Email = "admin1@gmail.com",
                    EmailConfirmed = true,
                    LockoutEnabled = false,
                    PhoneNumber = "+353 83 409 0398",
                    FirstName = "User",
                    LastName = "Admin",
                    SecurityStamp = Guid.NewGuid().ToString()
                };

                // cria usuario admin e atribui senha
                IdentityResult resultAdmin = _userManager.CreateAsync(admin, "Cr21081898@").Result;
                if (resultAdmin.Succeeded)
                {
                    //inclui o usuario na role admin
                    _userManager.AddToRoleAsync(admin, IdentityConfiguration.Admin).Wait();

                    //inclui as claims do usuario admin
                    //var adminClaims = _userManager.AddClaimAsync(admin, new Claim[]
                    //{
                    //    new Claim(JwtClaimTypes.Name, $"{admin.FirstName} {admin.LastName}"),
                    //    new Claim(JwtClaimTypes.GivenName, admin.FirstName),
                    //    new Claim(JwtClaimTypes.FamilyName, admin.LastName),
                    //    new Claim(JwtClaimTypes.Role, IdentityConfiguration.Admin)
                    //}).Result;

                    var adminClaims = _userManager.AddClaimsAsync(admin, new Claim[]
{
    new Claim(JwtClaimTypes.Name, $"{admin.FirstName} {admin.LastName}"),
    new Claim(JwtClaimTypes.GivenName, admin.FirstName),
    new Claim(JwtClaimTypes.FamilyName, admin.LastName),
    new Claim(JwtClaimTypes.Role, IdentityConfiguration.Admin)
}).Result;


                }

            }


            if (_userManager.FindByEmailAsync("client1@gmail.com").Result == null)
            {
                //define dados user admin
                ApplicationUser client = new ApplicationUser()
                {
                    UserName = "client",
                    NormalizedUserName = "CLIENT1",
                    Email = "client1@gmail.com",
                    EmailConfirmed = true,
                    LockoutEnabled = false,
                    PhoneNumber = "+353 83 409 0398",
                    FirstName = "User",
                    LastName = "Client",
                    SecurityStamp = Guid.NewGuid().ToString()
                };

                // cria usuario admin e atribui senha
                IdentityResult resultClient = _userManager.CreateAsync(client, "Cr21081898@").Result;
                if (resultClient.Succeeded)
                {
                    //inclui o usuario na role admin
                    _userManager.AddToRoleAsync(client, IdentityConfiguration.Admin).Wait();

                    //inclui as claims do usuario admin
                    //var adminClaims = _userManager.AddClaimAsync(client, new Claim[]
                    //{
                    //    new Claim(JwtClaimTypes.Name, $"{client.FirstName} {client.LastName}"),
                    //    new Claim(JwtClaimTypes.GivenName, client.FirstName),
                    //    new Claim(JwtClaimTypes.FamilyName, client.LastName),
                    //    new Claim(JwtClaimTypes.Role, IdentityConfiguration.Admin)
                    //}).Result;

                    var clientClaims = _userManager.AddClaimsAsync(client, new Claim[]
{
    new Claim(JwtClaimTypes.Name, $"{client.FirstName} {client.LastName}"),
    new Claim(JwtClaimTypes.GivenName, client.FirstName),
    new Claim(JwtClaimTypes.FamilyName, client.LastName),
    new Claim(JwtClaimTypes.Role, IdentityConfiguration.Admin)
}).Result;

                }

            }
        }
    }
}

