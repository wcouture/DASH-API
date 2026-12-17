using System.ComponentModel.DataAnnotations;

public class CoupleRequest {
    [Key]
    public int RequestId { get; set; }
    public int UserIdFrom { get; set; }
    public int UserIdTo { get; set; }
}