
using ContractsRepository;
using Microsoft.AspNetCore.Identity;
using ApplicationDbContextUser;
using ModelsJwtTokem;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Cryptography;
using Serilog;
using System.Security;

namespace TikMatcherServices;


public class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _configuration;
    private readonly IRefreshTokenRepo _tokenrepo;
    private readonly IDataBaseExecution _databaseExecution;

    private readonly UserManager<ApplicationUser> _usermanager;

    public JwtTokenService(IConfiguration configuration, IDataBaseExecution databaseExecution, IRefreshTokenRepo tokenrepo, UserManager<ApplicationUser> users)
    {
        _configuration = configuration;
        _tokenrepo = tokenrepo;
        _usermanager = users;
        _databaseExecution = databaseExecution;
    }

    public async Task<JwtTokenResponse?> GenerateTokenAsync(object? User)
    {

        ArgumentNullException.ThrowIfNull(User);

        if (User is ApplicationUser user)
        {

            try
            {
                var jwt = _configuration.GetSection("Jwt");

                var claims = new List<Claim>()
                {
                    new ("Name", user.UserName ?? ""),
                    new("UserIdentifier", user.Id.ToString() ?? ""),
                    new("Email", user.Email ?? ""),
                };

                foreach (var role in await _usermanager.GetRolesAsync(user))
                    claims.Add(new Claim("role", role));

                //generate key 
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));

                var expireAt = DateTime.UtcNow.AddMinutes(jwt.GetValue<int>("AccessTokenMinutes"));

                var accessToken = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
                {
                    SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
                    Audience = jwt["Audience"],
                    Issuer = jwt["Issuer"],
                    Subject = new ClaimsIdentity(claims)
                });


                string refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    
            
                await _tokenrepo.AddRefreshTokenAsync(new RefreshToken
                {
                    ExpiresAt = DateTime.UtcNow.AddDays(jwt.GetValue<int>("RefreshTokenDays")),
                    RefreshTokenHash = Hash(refreshToken),
                    UserId = user.Id,
                    RevokedAt = null

                });

                
                return new JwtTokenResponse(accessToken, expireAt, refreshToken);

            }
            catch (Exception ex)
            {
               Log.Error(ex, "Failed to generate refresh token");
            }

        }
        return null;

    }

    public string Hash(string Token)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Token)));
    }

    public async Task<bool> RevokeTokenAsync(string Token, Guid UserId)
    {
        return await _databaseExecution.ExecuteTransactionAsync(async () =>
        {
            try
            {
                var IsRevoked = await _tokenrepo.RevokeTokenAsync(Token, UserId);

                if(!IsRevoked) throw new SecurityException("Token not found or already revoked");

                return IsRevoked;

            }
            catch (Exception)
            {
                return false;
            }
            
        });

    }

}

