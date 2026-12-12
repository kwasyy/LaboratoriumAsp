namespace LabApp.Models;

public class AuthorItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public static class AuthorStoreMemory
{
    public static readonly List<AuthorItem> Authors = new()
    {
        new() { Id = 1, Name = "Stanisław Lem" },
        new() { Id = 2, Name = "Bolesław Prus" }
    };
}