namespace Cards625.Core.Models;

public class Card
{
    public int CardId { get; set; }
    public required string Name { get; set; }
    public required byte[] Image { get; set; }
    public required Category Category { get; set; }
}
