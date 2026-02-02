using finalProject.BL;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace finalProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuizsController : ControllerBase
    {
        // GET: api/<QuizsController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        [HttpGet("GetQuestions/{userId}")]
        public List<QuizQuestion> GetQuestions(int userId, int numberOfQuestions)
        {
            QuizManager q = new QuizManager();
            return q.GetQuizQuestions(userId, numberOfQuestions);
        }

        [HttpPost("CreateQuestion/{userId}")]
        public bool CreateQuestion(int userId)
        {
            QuizManager q = new QuizManager();
            return q.CreateQuizQuestion(userId);
        }

        [HttpDelete("DeleteQuestions/{userId}")]
        public bool DeleteQuizQuestions(int userId)
        {
            QuizManager quizManager = new QuizManager();
            return quizManager.DeleteQuizQuestions(userId);
        }
    }
}
