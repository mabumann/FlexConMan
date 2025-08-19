using FlexConMan_Monolith.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FlexConMan_Monolith;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        //builder.Services.AddDbContext<ApplicationDbContext>(options =>
        //    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        //builder.Services.AddDefaultIdentity<IdentityUser>(options =>
        //    {
        //        options.SignIn.RequireConfirmedAccount = false;
        //    })
        //    .AddEntityFrameworkStores<ApplicationDbContext>();

        // Add services to the container.
        builder.Services.AddRazorPages();
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
        builder.Services.AddIdentity<User, IdentityRole>(options => options.SignIn.RequireConfirmedAccount = false)
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders()
            .AddDefaultUI();

        builder.Services.AddRazorPages(options =>
            options.Conventions.AuthorizeFolder("/"));

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

            string[] roles = { "USER", "ADMIN" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var identityRole = new IdentityRole(role);
                    await roleManager.CreateAsync(identityRole);
                }
            }
            
            //var users = userManger.Users.ToList();
            //if (users.Any())
            //{
            //    var firstUser = users.First();
            //    if (!await userManger.IsInRoleAsync(firstUser, "ADMIN"))
            //    {
            //        await userManger.AddToRoleAsync(firstUser, "ADMIN");
            //    }
            //}
            //await SeedUsersAndRolesAsync(userManager, roleManager);
        }

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapRazorPages();

        app.Run();

        async Task SeedUsersAndRolesAsync(UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
        {
            // Create roles if they don't exist
            var adminRole = "ADMIN";
            var userRole = "USER";
            if (!await roleManager.RoleExistsAsync(adminRole))
                await roleManager.CreateAsync(new IdentityRole(adminRole));
            if (!await roleManager.RoleExistsAsync(userRole))
                await roleManager.CreateAsync(new IdentityRole(userRole));

            // Create admin user
            var adminEmail = "admin@flex.con";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new User();
                adminUser.Name = "Admin";
                adminUser.Firstname = "User";
                adminUser.UserName = adminEmail;
                adminUser.Email = adminEmail;
                adminUser.EmailConfirmed = false;
                adminUser.PhoneNumberConfirmed = false;
                adminUser.TwoFactorEnabled = false;
                adminUser.LockoutEnabled = false;
                adminUser.AccessFailedCount = 0;
                await userManager.CreateAsync(adminUser, "Admin123!");
                await userManager.AddToRoleAsync(adminUser, adminRole);
            }

            // Create normal user
            var userEmail = "mann@flex.con";
            var normalUser = await userManager.FindByEmailAsync(userEmail);
            if (normalUser == null)
            {
                normalUser = new User();
                normalUser.Name = "Mann";
                normalUser.Firstname = "User";
                normalUser.UserName = userEmail;
                normalUser.Email = userEmail;
                normalUser.EmailConfirmed = false;
                normalUser.PhoneNumberConfirmed = false;
                normalUser.TwoFactorEnabled = false;
                normalUser.LockoutEnabled = false;
                normalUser.AccessFailedCount = 0;

                await userManager.CreateAsync(normalUser, "Mann123!");
                await userManager.AddToRoleAsync(normalUser, userRole);
            }

            userEmail = "frau@flex.con";
            normalUser = await userManager.FindByEmailAsync(userEmail);
            if (normalUser == null)
            {
                normalUser = new User();
                normalUser.Name = "Frau";
                normalUser.Firstname = "User";
                normalUser.UserName = userEmail;
                normalUser.Email = userEmail;
                normalUser.EmailConfirmed = false;
                normalUser.PhoneNumberConfirmed = false;
                normalUser.TwoFactorEnabled = false;
                normalUser.LockoutEnabled = false;
                normalUser.AccessFailedCount = 0;

                await userManager.CreateAsync(normalUser, "Frau123!");
                await userManager.AddToRoleAsync(normalUser, userRole);
            }

            userEmail = "kind@flex.con";
            normalUser = await userManager.FindByEmailAsync(userEmail);
            if (normalUser == null)
            {
                normalUser = new User();
                normalUser.Name = "Kind";
                normalUser.Firstname = "User";
                normalUser.UserName = userEmail;
                normalUser.Email = userEmail;
                normalUser.EmailConfirmed = false;
                normalUser.PhoneNumberConfirmed = false;
                normalUser.TwoFactorEnabled = false;
                normalUser.LockoutEnabled = false;
                normalUser.AccessFailedCount = 0;

                await userManager.CreateAsync(normalUser, "Kind123!");
                await userManager.AddToRoleAsync(normalUser, userRole);
            }


        }
    }
}