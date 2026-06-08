using ExamMaster.Models; // ضروري عشان يتعرف على Question, AnswerOption, ExamResult
using Microsoft.EntityFrameworkCore; // ضروري عشان DbContext و DbSet
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace ExamMaster.Data
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Question> Questions { get; set; }
        public DbSet<AnswerOption> AnswerOptions { get; set; }
        public DbSet<ExamResult> ExamResults { get; set; }
    }

}
