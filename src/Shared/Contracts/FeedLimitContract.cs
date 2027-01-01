namespace Paperwire.Shared.Contracts;

/// <summary>ProblemDetails <c>type</c> values for feed-limit rejections (specs/07-extensibility.md §3.3).</summary>
public static class FeedLimitContract
{
    public const string FeedLimitProblemType = "urn:paperwire:feed-limit";
    public const string ManualSyncDisabledProblemType = "urn:paperwire:manual-sync-disabled";
    public const string ManualSyncCooldownProblemType = "urn:paperwire:manual-sync-cooldown";
}

/// <summary>Effective feed limits for the signed-in user, exposed on <c>GET /api/auth/me</c> (specs/07-extensibility.md §3.4).</summary>
public sealed record FeedLimitsDto
{
    /// <summary>Maximum non-paused, non-deleted feeds allowed; <see langword="null"/> means unlimited.</summary>
    public int? MaxActiveFeeds { get; init; }

    public int MinPollIntervalMinutes { get; init; } = 15;
    public int MaxPollIntervalMinutes { get; init; } = 1440;
    public bool AllowManualSync { get; init; } = true;
    public int? ManualSyncCooldownSeconds { get; init; }
}
