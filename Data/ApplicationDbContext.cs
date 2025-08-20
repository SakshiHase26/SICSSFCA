using System.Data.Entity;
using System.Reflection.Emit;
using WebApplication6.Models;

namespace WebApplication6.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() : base("DefaultConnection") { }

        // Ensure both tables exist
        public DbSet<StudentModel> Student { get; set; }
        public DbSet<QRScanRecordsModel> QRScanRecords { get; set; }
      
        public DbSet<AccessLogsModel> AccessLogs { get; set; }
        public DbSet<AttendanceModel> Attendance { get; set; }
        public DbSet<Holiday> Holidays { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentModel>().ToTable("Student"); // Ensure EF maps correctly
            base.OnModelCreating(modelBuilder);

            // Student - AccessLogs (One-to-Many)
            modelBuilder.Entity<AccessLogsModel>()
                .HasRequired(a => a.Student)
                .WithMany(s => s.AccessLogs)
                .HasForeignKey(a => a.StudID)
                .WillCascadeOnDelete(false);

            // Student - Attendance (One-to-Many)
            modelBuilder.Entity<AttendanceModel>()
                .HasRequired(a => a.Student)
                .WithMany(s => s.Attendance)
                .HasForeignKey(a => a.StudID)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }


    }
}
