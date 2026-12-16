

using ModelsJwtTokem;

public interface IJwtTokenService
{
     public Task<JwtTokenResponse?> GenerateTokenAsync(object? user); 
     public Task<bool> RevokeTokenAsync(string Token, Guid UserId);
     public string Hash(string Token); 

}