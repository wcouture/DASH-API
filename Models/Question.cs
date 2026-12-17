using System.ComponentModel.DataAnnotations;

public class Question {
    [Key]
    public int QuestionId { get; set; }
    public DateTime Date { get; set; }
    public string Text { get; set; } = "";
}