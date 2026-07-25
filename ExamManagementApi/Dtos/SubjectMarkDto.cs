using System.ComponentModel.DataAnnotations;

namespace ExamManagementApi.Dtos;

public sealed class SubjectMarkDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a valid subject.")]
    public int SubjectId { get; set; }

    [Range(0, 100, ErrorMessage = "Marks must be between 0 and 100.")]
    public int Marks { get; set; }
}
