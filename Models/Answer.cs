using System.ComponentModel.DataAnnotations;

public class Answer {
    [Key]
    public int AnswerId { get; set; }
    public int QuestionId { get; set; }
    public int UserId { get; set; }
    public string Text { get; set; } = "";
}