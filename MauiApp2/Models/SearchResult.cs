namespace MauiApp2.Models;

public class SearchResult
{
    public bool IsError { get; init; }
    public string Message { get; init; } = "";
    public IReadOnlyList<WalkRoute> Routes { get; init; } = [];

    public static SearchResult Ok(IReadOnlyList<WalkRoute> routes) => new() { Routes = routes };

    public static SearchResult Fail(string message) => new() { IsError = true, Message = message };
}
