namespace TCheckAPI.Models;

public class RegularExpression
{
    public string Id { get; set; }
    public required string Bank { get; set; }
    public required string Expression { get; set; }
    public required string Color { get; set; }
    public required string TransactionType { get; set; }
    public required string TransactionTemplate { get; set; }
}