using Microsoft.EntityFrameworkCore;

public class QuestionService : IQuestionService
{
    private readonly DASHDataContext _context;

    public QuestionService(DASHDataContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Question>> GetAllQuestionsAsync()
    {
        return await _context.Questions.OrderByDescending(q => q.Date).Take(20).ToListAsync();
    }

    public async Task<Question> CreateQuestionAsync(string text)
    {
        var question = new Question
        {
            Date = DateTime.UtcNow,
            Text = text
        };
        _context.Questions.Add(question);
        await _context.SaveChangesAsync();
        return question;
    }

    public async Task<IEnumerable<Answer>> GetAnswersForQuestionAsync(int questionId)
    {
        return await _context.Answers.Where(a => a.QuestionId == questionId).ToListAsync();
    }

    public async Task AnswerQuestionAsync(int questionId, int userId, string text)
    {
        var answer = new Answer
        {
            QuestionId = questionId,
            UserId = userId,
            Text = text
        };
        _context.Answers.Add(answer);
        await _context.SaveChangesAsync();
    }
}