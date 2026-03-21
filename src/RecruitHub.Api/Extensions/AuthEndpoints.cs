using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.IdentityModel.Tokens;
using RecruitHub.Core.DTOs;
using RecruitHub.Core.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RecruitHub.Api.Extensions
{
    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/auth");

            //Register

            group.MapPost("/register", async (RegisterRequests request, UserManager<AppUser> userManager) => {
                var allowedRoles = new[] { "Employer", "Applicant" };

                if (!allowedRoles.Contains(request.Role))
                {
                    return Results.BadRequest("Invalid Role. You can only register as an 'Employer' or 'Applicant'.");
                }

                var user = new AppUser
                {
                    UserName = request.Email,
                    Email = request.Email,
                    FullName = request.FullName
                };
                var existingUser = await userManager.FindByEmailAsync(request.Email);
                if(existingUser != null) return Results.BadRequest("Email already in use");


                var result = await userManager.CreateAsync(user, request.Password);

                if (!result.Succeeded) return Results.BadRequest(result.Errors);

                await userManager.AddToRoleAsync(user, request.Role);
                return Results.Ok($"User registered successfully as a/an {request.Role}");


            }).AllowAnonymous();


            //Login

            group.MapPost("/login", async (LoginRequests request, UserManager<AppUser> userManagement, IConfiguration config) =>
            {
                var user = await userManagement.FindByEmailAsync(request.Email);

                if(user == null || !await userManagement.CheckPasswordAsync(user, request.Password))
                {
                    return Results.Unauthorized();

                }

                var userRoles = await userManagement.GetRolesAsync(user);
                var token = GenerateJwtToken(user, userRoles, config);

                return Results.Ok(new AuthResponse(token, user.Email!, user.FullName));
            }).AllowAnonymous();
            
        }


        private static string GenerateJwtToken(AppUser user, IList<string> roles, IConfiguration config)
        {
            var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!),
            new(ClaimTypes.Name, user.FullName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

            foreach (var role in roles) claims.Add(new Claim(ClaimTypes.Role, role));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["JwtSettings:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: config["JwtSettings:Issuer"],
                audience: config["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(config["JwtSettings:DurationInMinutes"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
