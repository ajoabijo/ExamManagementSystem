using ExamManagementApi.Dtos;

namespace ExamManagementApi.Services;

public interface IExamService
{
    Task<IReadOnlyList<ExamResultDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<ExamResultDto?> GetByIdAsync(int masterId, CancellationToken cancellationToken);
    Task<ExamResultDto> CreateAsync(ExamCreateDto request, CancellationToken cancellationToken);
}
