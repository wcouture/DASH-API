using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("question")]
public class QuestionController : ControllerBase
{
    private readonly IQuestionService _questionService;

    public QuestionController(IQuestionService questionService)
    {
        _questionService = questionService;
    }
    [HttpGet("/questions")]
    public async Task<IEnumerable<Question>> GetAllQuestionsAsync()
    {
        return await _questionService.GetAllQuestionsAsync();
    }

    [HttpGet("{questionId}/answers")]
    public async Task<IEnumerable<Answer>> GetAnswersForQuestionAsync(int questionId)
    {
        return await _questionService.GetAnswersForQuestionAsync(questionId);
    }

    [HttpPost("{questionId}/answer")]
    public async Task AnswerQuestionAsync(int questionId, int userId, string text)
    {
        await _questionService.AnswerQuestionAsync(questionId, userId, text);
    }
}