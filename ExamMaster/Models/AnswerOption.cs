using System.Collections.Generic;      // عشان List<T>

namespace ExamMaster.Models
{
    public class AnswerOption
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public int QuestionId { get; set; }
    }

}

