using ExamManagementApi.Data;
using ExamManagementApi.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamManagementApi.Controllers;

[ApiController]
[Route("api/subjects")]
public sealed class SubjectsController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SubjectLookupDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SubjectLookupDto>>> Search(
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var query = context.Subjects.AsNoTracking();
        var term = search?.Trim();

        if (!string.IsNullOrWhiteSpace(term))
        {
            query = query.Where(subject => subject.SubjectName.Contains(term));
        }

        var subjects = await query
            .OrderBy(subject => subject.SubjectName)
            .Take(20)
            .Select(subject => new SubjectLookupDto(
                subject.SubjectId,
                subject.SubjectName))
            .ToListAsync(cancellationToken);

        return Ok(subjects);
    }
}
