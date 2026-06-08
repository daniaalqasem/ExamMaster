using System.Collections.Generic;      // عشان List<T>

namespace ExamMaster.Models
{
    public class Question
    {

        public int Id { get; set; }
        public string Text { get; set; }
        public List<AnswerOption> Options { get; set; }
        public int CorrectOptionId { get; set; }


    }
}

