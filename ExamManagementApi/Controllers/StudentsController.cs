using ExamManagementApi.Data;
using ExamManagementApi.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamManagementApi.Controllers;

[ApiController]
[Route("api/students")]
public sealed class StudentsController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<StudentLookupDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<StudentLookupDto>>> Search(
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var query = context.Students.AsNoTracking();
        var term = search?.Trim();

        if (!string.IsNullOrWhiteSpace(term))
        {
            query = query.Where(student =>
                student.StudentName.Contains(term) || student.Mail.Contains(term));
        }

        var students = await query
            .OrderBy(student => student.StudentName)
            .Take(20)
            .Select(student => new StudentLookupDto(
                student.StudentId,
                student.StudentName,
                student.Mail))
            .ToListAsync(cancellationToken);

        return Ok(students);
    }
}
