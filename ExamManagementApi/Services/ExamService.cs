using ExamManagementApi.Common;
using ExamManagementApi.Data;
using ExamManagementApi.Dtos;
using ExamManagementApi.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ExamManagementApi.Services;

public sealed class ExamService(AppDbContext context) : IExamService
{
    public async Task<IReadOnlyList<ExamResultDto>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await BuildResultQuery()
            .OrderByDescending(exam => exam.CreateTime)
            .ThenByDescending(exam => exam.MasterId)
            .ToListAsync(cancellationToken);
    }

    public async Task<ExamResultDto?> GetByIdAsync(
        int masterId,
        CancellationToken cancellationToken)
    {
        return await BuildResultQuery()
            .SingleOrDefaultAsync(exam => exam.MasterId == masterId, cancellationToken);
    }

    public async Task<ExamResultDto> CreateAsync(
        ExamCreateDto request,
        CancellationToken cancellationToken)
    {
        if (request.Subjects.Count == 0)
        {
            throw new RequestValidationException("Add at least one subject before saving the exam.");
        }

        var duplicateSubjectIds = request.Subjects
            .GroupBy(subject => subject.SubjectId)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToList();

        if (duplicateSubjectIds.Count > 0)
        {
            throw new RequestValidationException(
                "The same subject cannot be added more than once.");
        }

        var studentExists = await context.Students
            .AsNoTracking()
            .AnyAsync(student => student.StudentId == request.StudentId, cancellationToken);

        if (!studentExists)
        {
            throw new NotFoundException("The selected student no longer exists.");
        }

        var existingExam = await context.ExamMasters
            .AsNoTracking()
            .AnyAsync(
                exam => exam.StudentId == request.StudentId
                    && exam.ExamYear == request.ExamYear,
                cancellationToken);

        if (existingExam)
        {
            throw new ConflictException(
                "An exam result already exists for the selected student and exam year.");
        }

        var requestedSubjectIds = request.Subjects
            .Select(subject => subject.SubjectId)
            .Distinct()
            .ToArray();

        var existingSubjectIds = await context.Subjects
            .AsNoTracking()
            .Where(subject => requestedSubjectIds.Contains(subject.SubjectId))
            .Select(subject => subject.SubjectId)
            .ToListAsync(cancellationToken);

        var missingSubjectIds = requestedSubjectIds.Except(existingSubjectIds).ToList();
        if (missingSubjectIds.Count > 0)
        {
            throw new NotFoundException(
                $"The following subject IDs do not exist: {string.Join(", ", missingSubjectIds)}.");
        }

        // Total and result are calculated only on the server. The client cannot submit them.
        var totalMark = request.Subjects.Sum(subject => subject.Marks);
        var passOrFail = request.Subjects.All(subject => subject.Marks >= 25)
            ? "PASS"
            : "FAIL";

        var exam = new ExamMaster
        {
            StudentId = request.StudentId,
            ExamYear = request.ExamYear,
            TotalMark = totalMark,
            PassOrFail = passOrFail,
            CreateTime = DateTime.UtcNow,
            Details = request.Subjects.Select(subject => new ExamDtls
            {
                SubjectId = subject.SubjectId,
                Marks = subject.Marks
            }).ToList()
        };

        await using var transaction = await context.Database
            .BeginTransactionAsync(cancellationToken);

        try
        {
            context.ExamMasters.Add(exam);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            await transaction.RollbackAsync(cancellationToken);
            throw new ConflictException(
                "An exam result already exists for this student and exam year.");
        }

        return await GetByIdAsync(exam.MasterId, cancellationToken)
            ?? throw new InvalidOperationException(
                "The exam was saved, but the saved result could not be reloaded.");
    }

    private IQueryable<ExamResultDto> BuildResultQuery()
    {
        return context.ExamMasters
            .AsNoTracking()
            .Select(exam => new ExamResultDto
            {
                MasterId = exam.MasterId,
                StudentId = exam.StudentId,
                StudentName = exam.Student.StudentName,
                StudentMail = exam.Student.Mail,
                ExamYear = exam.ExamYear,
                TotalMark = exam.TotalMark,
                PassOrFail = exam.PassOrFail,
                CreateTime = exam.CreateTime,
                Subjects = exam.Details
                    .OrderBy(detail => detail.Subject.SubjectName)
                    .Select(detail => new ExamSubjectResultDto
                    {
                        DtlsId = detail.DtlsId,
                        SubjectId = detail.SubjectId,
                        SubjectName = detail.Subject.SubjectName,
                        Marks = detail.Marks
                    })
                    .ToList()
            });
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException exception)
    {
        return exception.InnerException is SqlException sqlException
            && sqlException.Number is 2601 or 2627;
    }
}
