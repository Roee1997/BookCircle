using finalProject.DAL;
using Microsoft.AspNetCore.Mvc;

namespace finalProject.BL
{
    public class QuizManager
    {
        public bool CreateQuizQuestion(int userId)
        {
            DBservices dbs = new DBservices();
            return dbs.CreateQuizQuestion(userId); 
        }

        public List<QuizQuestion> GetQuizQuestions(int userId, int numberOfQuestions)
        {
            DBservices dbs = new DBservices();
            return dbs.GetQuizQuestions(userId, numberOfQuestions);
        }

        public bool DeleteQuizQuestions(int userId)
        {
            DBservices dbs = new DBservices();
            return dbs.DeleteQuestionsByUserId(userId);
        }

    }
}
