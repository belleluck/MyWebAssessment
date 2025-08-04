using Microsoft.EntityFrameworkCore;

namespace MyWebAssessment.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<ProjectModel> Projects { get; set; }
        public DbSet<TaskItemModel> TaskItems { get; set; }
        public DbSet<WorkSheetEntryModel> WorkSheetEntries { get; set; }
    }
}
