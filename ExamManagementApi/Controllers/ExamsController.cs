using ExamManagementApi.Dtos;
using ExamManagementApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExamManagementApi.Controllers;

[ApiController]
[Route("api/exams")]
public sealed class ExamsController(IExamService examService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ExamResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ExamResultDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var exams = await examService.GetAllAsync(cancellationToken);
        return Ok(exams);
    }

    [HttpGet("{masterId:int}")]
    [ProducesResponseType(typeof(ExamResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExamResultDto>> GetById(
        int masterId,
        CancellationToken cancellationToken)
    {
        var exam = await examService.GetByIdAsync(masterId, cancellationToken);
        return exam is null
            ? NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Record not found",
                Detail = $"Exam result with Master ID {masterId} was not found."
            })
            : Ok(exam);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ExamResultDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ExamResultDto>> Create(
        [FromBody] ExamCreateDto request,
        CancellationToken cancellationToken)
    {
        var savedExam = await examService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { masterId = savedExam.MasterId },
            savedExam);
    }
}
