using ExamManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamManagementApi.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<StudentMst> Students => Set<StudentMst>();
    public DbSet<SubjectMst> Subjects => Set<SubjectMst>();
    public DbSet<ExamMaster> ExamMasters => Set<ExamMaster>();
    public DbSet<ExamDtls> ExamDetails => Set<ExamDtls>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StudentMst>(entity =>
        {
            entity.ToTable("StudentMst", table =>
                table.HasCheckConstraint(
                    "CK_StudentMst_StudentName_Length",
                    "LEN(LTRIM(RTRIM([StudentName]))) BETWEEN 5 AND 250"));

            entity.HasKey(student => student.StudentId);
            entity.Property(student => student.StudentId).HasColumnName("StudentID");
            entity.Property(student => student.StudentName)
                .HasMaxLength(250)
                .IsRequired();
            entity.Property(student => student.Mail)
                .HasMaxLength(320)
                .IsRequired();
            entity.HasIndex(student => student.Mail)
                .IsUnique()
                .HasDatabaseName("UX_StudentMst_Mail");
        });

        modelBuilder.Entity<SubjectMst>(entity =>
        {
            entity.ToTable("SubjectMst");
            entity.HasKey(subject => subject.SubjectId);
            entity.Property(subject => subject.SubjectId).HasColumnName("SubjectID");
            entity.Property(subject => subject.SubjectName)
                .HasMaxLength(150)
                .IsRequired();
            entity.HasIndex(subject => subject.SubjectName)
                .IsUnique()
                .HasDatabaseName("UX_SubjectMst_SubjectName");
        });

        modelBuilder.Entity<ExamMaster>(entity =>
        {
            entity.ToTable("ExamMaster");
            entity.HasKey(exam => exam.MasterId);
            entity.Property(exam => exam.MasterId).HasColumnName("MasterID");
            entity.Property(exam => exam.StudentId).HasColumnName("StudentID");
            entity.Property(exam => exam.TotalMark).HasDefaultValue(0);
            entity.Property(exam => exam.PassOrFail)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("FAIL");
            entity.Property(exam => exam.CreateTime)
                .HasColumnType("datetime2(0)")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasIndex(exam => new { exam.StudentId, exam.ExamYear })
                .IsUnique()
                .HasDatabaseName("UQ_ExamMaster_StudentID_ExamYear");

            entity.HasOne(exam => exam.Student)
                .WithMany(student => student.Exams)
                .HasForeignKey(exam => exam.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ExamDtls>(entity =>
        {
            entity.ToTable("ExamDtls", table =>
            {
                table.HasTrigger("TR_ExamDtls_RecalculateMaster");
                table.UseSqlOutputClause(false);
            });

            entity.HasKey(detail => detail.DtlsId);
            entity.Property(detail => detail.DtlsId).HasColumnName("DtlsID");
            entity.Property(detail => detail.MasterId).HasColumnName("MasterID");
            entity.Property(detail => detail.SubjectId).HasColumnName("SubjectID");

            entity.HasIndex(detail => new { detail.MasterId, detail.SubjectId })
                .IsUnique()
                .HasDatabaseName("UQ_ExamDtls_MasterID_SubjectID");

            entity.HasOne(detail => detail.ExamMaster)
                .WithMany(exam => exam.Details)
                .HasForeignKey(detail => detail.MasterId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(detail => detail.Subject)
                .WithMany(subject => subject.ExamDetails)
                .HasForeignKey(detail => detail.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
