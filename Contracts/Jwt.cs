

using ModelsJwtTokem;

public interface IJwtTokenService
{
     public Task<JwtTokenResponse?> GenerateTokenAsync(object? user); 
     public Task<bool> RevokeTokenAsync(string Token);
     public string Hash(string Token); 

}