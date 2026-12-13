namespace ModelsJwtTokem; 

public class RefreshToken
{
    public Guid RefreshTokenId {get;set;}
    public Guid UserId {get;set;} //fk 
    public bool Revoked {get;set;} = false;
    public string RefreshTokenHash {get;set;} = string.Empty;
    public DateTime? ExpiresAt {get;set;}
    public DateTime? RevokedAt {get;set;}
}


public record JwtTokenResponse(string AccessToken , DateTime ExpiresAt , string RefreshToken);

