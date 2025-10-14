namespace MSK_backend.Domain;

public class Comment
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string SuggestionId { get; set; } = "";
    public string Author { get; set; } = "admin@company.com";
    public string Text { get; set; } = "";
    public DateTime Date { get; set; } = DateTime.UtcNow;
}

