using System.ComponentModel.DataAnnotations;

public class User {
    [Key]
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
}