namespace ModelsJwtTokem; 

public class RefreshToken
{
    public int Id {get;set;}
    public Guid UserId {get;set;}
    public string TokenHash {get;set;} = string.Empty;
    public DateTime ExpiresAt {get;set;}
    public DateTime RevokedAt {get;set;}
}