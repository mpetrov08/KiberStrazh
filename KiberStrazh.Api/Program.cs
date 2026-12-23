using KiberStrazh.Api.Security;
using KiberStrazh.Core.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;

namespace KiberStrazh.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddApplicationDbContext(builder.Configuration);
            builder.Services.AddApplicationServices(builder.Configuration);
            builder.Services
                .AddAuthentication("Agent")
                .AddScheme<AuthenticationSchemeOptions, AgentAuthenticationHandler>(
                    "Agent", options => { });
            builder.Services.AddDataProtection();
            builder.Services.AddAuthorization();
            builder.Services.AddSingleton<ITokenProtectionService, TokenProtectionService>();

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
