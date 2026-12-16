public interface IQuestionService
{
    Task<IEnumerable<Question>> GetAllQuestionsAsync();
    Task<Question> CreateQuestionAsync(string text);
    Task<IEnumerable<Answer>> GetAnswersForQuestionAsync(int questionId);
    Task AnswerQuestionAsync(int questionId, int userId, string text);
}