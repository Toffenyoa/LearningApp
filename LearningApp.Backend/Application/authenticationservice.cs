/*  Authentication                  Authorization
 *  Who are you?	                What are you allowed to do?
 *  Verify credentials	            Verify permissions
 *  Establish identity	            Enforce access restrictions
 *  Login, password verification	Roles, policies, resource ownership
 */

// JWT (JSON Web Token)
/* PAYLOAD
 * {
 *  "sub": "42",
 *  "iss": "LearningApp.Backend",
 *  "aud": "LearningApp",
 *  "exp": 1797597480
 * }
*/

/*------------C# CLAIMS ------------
using System.Security.Claims;
Claim claim = new("userId", "42");
List < Claim > claims
{
    Claim claim = new("userId", "42");
    Claim claim = new("name", "Klaus");
} 

Microsoft.AspNetCore.Authentication.JwtBearer
------------ HOTWTO USE ------------
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

public void ConfigureServices(IServiceCollection services)
{
    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = "your_issuer",
                    ValidAudience = "your_audience",
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("your_secret_key"))
                };
            });

    // Other configurations...
    }
*/

using LearningApp.Backend.Domain;
using Microsoft.AspNetCore.Identity;
using System.Xml.Linq;
using static LearningApp.Backend.Domain.UserCtrls;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;

namespace LearningApp.Backend.Application
{
    public class Tokenizer
    {
        public string Key { get; set; }

        public Tokenizer()
        {
            
        }
    }

    public class AuthenticationService
    {
        private readonly PasswordHasher<User> hasher = new();
        

        public static String generateSecurityKey()
        {
            byte[] securityKey = RandomNumberGenerator.GetBytes(32);
            return Convert.ToBase64String(securityKey);
        }
        public String CreateHash(User user, String password)
        {            
            return hasher.HashPassword(user, password);
        }

        public User RequestToUser(RegistrationRequest request)
        {
            User user = new(request.Name, request.EMail);
           
            user.PasswordHash = CreateHash(user, request.Password);

            return user;
        }

        public bool AuthenticateUser(User user,String password)
        {
            PasswordHasher<User> hasher = new();
            PasswordVerificationResult result = hasher.VerifyHashedPassword(
                user, user.PasswordHash, password);
           
            return result == PasswordVerificationResult.SuccessRehashNeeded || result == PasswordVerificationResult.Success;
        }
    }
}