
using TikCommentResponseModel;
using TikRepostResponseModel;
using TikUserPostResponseModel;

namespace ContractsTikContent;


public interface ITikContent
{
    public Task<TikUserPostResponse?> GetUserPosts(string username , string cursor, CancellationToken ct);
    public Task<TikRepostResponse?> GetUserReposts(string username , string cursor, CancellationToken ct);

    public Task<TikCommentResponse?> GetVideoComments(string VideoId, string? filter, string cursor, CancellationToken ct);
    
}