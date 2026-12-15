using Microsoft.AspNetCore.Identity;

namespace KiberStrazh.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static async Task CreateRolesAsync(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles =
            {
                "SystemAdmin",
                "SchoolAdmin",
                "Teacher"
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }
    }
}
