
namespace TikMatchEnums;


public enum FileType
{
    None,
    TikTok
}

public enum SearchType
{
    None,
    Followers,
    Following,
    PostComments,
    RepostComments,
}


public enum DeferredSearchStatus
{
    Pending,
    Publishing,
    Queued,
    Completed,
    Failed,
}

public enum TikTokAccountStatus
{
    Unknown,
    Active,
    Deleted,
    Suspended,
    Blocked

}

public enum Tier { Starter, Pro, Scale, Enterprise }

public enum SubscriptionStatus { Trial, Active, PastDue, Canceled }

