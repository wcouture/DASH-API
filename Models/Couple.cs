using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Couple {
    [Key]
    public int CoupleId { get; set; }
    [ForeignKey("User1")]
    public int User1Id { get; set; }
    [ForeignKey("User2")]
    public int User2Id { get; set; }
    public DateTime? CreatedDate { get; set; } = DateTime.UtcNow;
    public DateOnly? AnniversaryDate { get; set; }
}