using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;      // عشان List<T>

namespace ExamMaster.Models
{
    public class ExamResult
    {
        public int Id { get; set; }
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public double ScorePercentage { get; set; }
        public string UserId { get; set; }     // مهم
        public IdentityUser User { get; set; } // علاقة
    }

}
