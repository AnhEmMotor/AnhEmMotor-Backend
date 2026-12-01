namespace Application.Features.ChatTools.Common;

public sealed record ChatToolEnvelopeMeta(
    DateTimeOffset AsOf,
    string Source,
    IReadOnlyDictionary<string, string> FiltersApplied,
    string? Definition,
    string? Currency,
    IReadOnlyList<string>? Warnings = null);

public sealed record ChatToolEnvelope<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    bool Truncated,
    DateTimeOffset AsOf,
    string Timezone,
    string Source,
    IReadOnlyDictionary<string, string> FiltersApplied,
    string? Definition,
    string? Currency,
    IReadOnlyList<string> Warnings)
{
    public static ChatToolEnvelope<T> Wrap(ChatToolResult<T> inner, ChatToolEnvelopeMeta meta) => new(
        inner.Items,
        inner.TotalCount,
        inner.Truncated,
        meta.AsOf,
        "Asia/Ho_Chi_Minh",
        meta.Source,
        meta.FiltersApplied,
        meta.Definition,
        meta.Currency,
        meta.Warnings ?? []);

    public static ChatToolEnvelope<T> WrapSingle(T item, ChatToolEnvelopeMeta meta) => Wrap(
        new ChatToolResult<T>([item], 1, false),
        meta);
}
