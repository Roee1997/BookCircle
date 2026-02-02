using Microsoft.AspNetCore.Mvc;

namespace finalProject.BL
{
    public class QuizQuestion
    {
        public int QuestionId { get; set; }
        public int UserId { get; set; }
        public string QuestionText { get; set; }
        public string CorrectAnswer { get; set; }
        public string WrongAnswer1 { get; set; }
        public string WrongAnswer2 { get; set; }
        public string WrongAnswer3 { get; set; }


      

    }

}
