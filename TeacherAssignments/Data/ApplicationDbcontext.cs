using Microsoft.EntityFrameworkCore;
using TryWeb.Models;

namespace TryWeb.Data
{
    public class ApplicationDbcontext : DbContext
    {
        public ApplicationDbcontext(DbContextOptions<ApplicationDbcontext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Assignment>().HasKey(x => x.AssignmentID);

            modelBuilder.Entity<Assignment>().HasOne(x => x.Teacher).WithMany(x=>x.Assignments).HasForeignKey(x=>x.TeacherID);
            modelBuilder.Entity<Assignment>().HasOne(x => x.Subject).WithMany(x=>x.Assignments).HasForeignKey(x=>x.SubjectID);



        }
        public DbSet<Subject> subjects{ get; set; }
        public DbSet<Assignment> assignment{ get;set; }

        public DbSet<Teacher> teacher{ get; set; }  
    }
}
