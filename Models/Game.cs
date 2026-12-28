using System.ComponentModel.DataAnnotations;

public class Game {
    [Key]
    public int GameId { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string GameIdentifier { get; set; } = "";
}
