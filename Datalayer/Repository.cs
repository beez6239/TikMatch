

using System.Security.Cryptography;
using System.Text;
using ContractsRepository;
using Datalayer;
using Microsoft.EntityFrameworkCore;
using ModelsJwtTokem;
using TikTokDbModels;

namespace DatalayerRepository;


public class DataBaseExecution(ApplicationDbContext dbcontext) : IDataBaseExecution
{
    private readonly ApplicationDbContext _dbcontext = dbcontext;

    public async Task<T> ExecuteTransactionAsync<T>(Func<Task<T>> task)
    {
        await using var transaction = await _dbcontext.Database.BeginTransactionAsync();

        try
        {
            var result = await task();
            await transaction.CommitAsync();
            return result;
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}

public class TikTokAccountRepo : ITikTokAccountRepo
{
    public Task<bool> AddTikTokAccount(TikTokAccount account)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteTikTokAccount(Guid AccountId)
    {
        throw new NotImplementedException();
    }

    public Task<object> GetTikTokAccount(Guid AccountId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateTikTokAccount(object account, Guid AccountId)
    {
        throw new NotImplementedException();
    }
}


public class DeferredSearchRepo : IDeferredSearchRepo
{
    public Task<bool> AddDeferredSearch(object account)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteDeferredSearches(Guid SearchId)
    {
        throw new NotImplementedException();
    }

    public Task<DeferredSearch> GetDeferredSearches(Guid AccountId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateDeferredSearch(object searchitem, Guid AccountId)
    {
        throw new NotImplementedException();
    }
}


public class AutomationUsageRepo : IAutomationUsageRepo
{
    public Task<bool> AddDAutomationUsage(Guid UserId, object AutomationUsage)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAutomationUsage(Guid UserId)
    {
        throw new NotImplementedException();
    }

    public Task<AutomationUsage> GetAutomationUsage(Guid UserId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateAutomationUsage(Guid UserId, object AutomationUsage)
    {
        throw new NotImplementedException();
    }
}


public class RefreshTokenRepo(ApplicationDbContext dbcontext) : IRefreshTokenRepo
{
    private readonly ApplicationDbContext _dbcontext = dbcontext;

    private static string HashToken(string Token)
    {
       return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Token))); 
    }

    public async Task<bool> AddRefreshTokenAsync(RefreshToken token)
    {
        ArgumentNullException.ThrowIfNull(token);

        await _dbcontext.RefreshTokens.AddAsync(token, CancellationToken.None);

        return await _dbcontext.SaveChangesAsync() > 0;

    }

    public async Task<bool> DeleteRefreshTokenAsync(string Token)
    {
        ArgumentException.ThrowIfNullOrEmpty(Token);

        var hash = HashToken(Token);

        var token = await _dbcontext.RefreshTokens.FirstOrDefaultAsync(x => x.RefreshTokenHash == hash);
        if (token != null) _dbcontext.RefreshTokens.Remove(token);

        return await _dbcontext.SaveChangesAsync() > 0;
    }

    public async Task<RefreshToken?> GetRefreshTokenAsync(string Token, Guid UserId)
    {
        if (string.IsNullOrEmpty(Token)) return null!;

        var hash = HashToken(Token);

        return await _dbcontext.RefreshTokens.FirstOrDefaultAsync(x => x.RefreshTokenHash == hash
                                          && x.ExpiresAt > DateTime.UtcNow
                                          && x!.Revoked
                                          && x.RevokedAt == null);

    }

    public async Task<bool> RevokeTokenAsync(string Token, Guid UserId)
    {
        ArgumentException.ThrowIfNullOrEmpty(Token);

        var hash = HashToken(Token);

        var rowaffected = await _dbcontext.RefreshTokens.Where(x => x.RefreshTokenHash == hash
                                                                         && x.UserId == UserId)
                                                        .ExecuteUpdateAsync(setter => setter
                                                        .SetProperty(x => x.Revoked, true)
                                                        .SetProperty(x => x.RevokedAt, DateTime.UtcNow));

        return rowaffected > 0;
    }

    public async Task<bool> UpdateRefreshTokenAsync(RefreshToken Token) 
    {
        ArgumentNullException.ThrowIfNull(Token);

        var rowsaffected = await _dbcontext.RefreshTokens.Where(x => x.RefreshTokenHash == Token.RefreshTokenHash).ExecuteUpdateAsync(set =>

        set.SetProperty(x => x.Revoked, Token.Revoked)

        .SetProperty(x => x.RefreshTokenHash, Token.RefreshTokenHash).SetProperty(x => x.ExpiresAt, Token.ExpiresAt)
        .SetProperty(x => x.RevokedAt, Token.RevokedAt));

        if (rowsaffected <= 0) throw new InvalidOperationException("Update token failed: token not found or already revoked.");

        return true;
    }
}


