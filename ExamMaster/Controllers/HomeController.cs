using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using ExamMaster.Data;
using ExamMaster.Models;

namespace ExamMaster.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExamController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ExamController(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        //  جلب الأسئلة مع البحث + الترتيب + الصفحات
        [HttpGet("questions")]
        public IActionResult GetQuestions(int pageNumber = 1, string search = "", string sortOrder = "")
        {
            int pageSize = 5;

            var questions = _context.Questions
                .Include(q => q.Options)
                .AsQueryable();

            //  بحث
            if (!string.IsNullOrEmpty(search))
            {
                questions = questions.Where(q =>
                    q.Text.Contains(search) ||
                    q.Options.Any(o => o.Text.Contains(search)));
            }

            //  ترتيب
            if (sortOrder == "asc")
                questions = questions.OrderBy(q => q.Text);
            else if (sortOrder == "desc")
                questions = questions.OrderByDescending(q => q.Text);
            else
                questions = questions.OrderBy(q => q.Id);

            int total = questions.Count();

            var data = questions
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            int totalPages = (int)Math.Ceiling(total / (double)pageSize);

            return Ok(new
            {
                pageNumber,
                totalPages,
                data
            });
        }

        // إرسال الإجابات
        [HttpPost("submit")]
        public async Task<IActionResult> Submit([FromBody] Dictionary<int, int> answers)
        {
            var questions = _context.Questions
                .Include(q => q.Options)
                .ToList();

            int correct = 0;
            var details = new List<object>();

            foreach (var q in questions)
            {
                int? userAnswer = answers.ContainsKey(q.Id) ? answers[q.Id] : null;
                bool isCorrect = userAnswer == q.CorrectOptionId;

                if (isCorrect) correct++;

                details.Add(new
                {
                    questionId = q.Id,
                    correctOptionId = q.CorrectOptionId,
                    userAnswerId = userAnswer
                });
            }

            int total = questions.Count;
            double score = Math.Round((double)correct / total * 100, 2);

            return Ok(new
            {
                score,
                correct,
                total,
                details
            });
        }
    }
}

