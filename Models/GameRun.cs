using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class GameRun {
    [Key]
    public int GameRunId { get; set; }
    
    public int GameId { get; set; }
    
    [ForeignKey("GameId")]
    public Game? Game { get; set; }
    
    public int CoupleId { get; set; }
    
    [ForeignKey("CoupleId")]
    public Couple? Couple { get; set; }
    
    public bool IsActive { get; set; }
    public string GameState { get; set; } = "";
}
