using System.ComponentModel.DataAnnotations;

namespace ExamManagementApi.Dtos;

public sealed class ExamCreateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a valid student.")]
    public int StudentId { get; set; }

    [Range(1900, 2100, ErrorMessage = "Exam year must be between 1900 and 2100.")]
    public int ExamYear { get; set; }

    [Required(ErrorMessage = "At least one subject is required.")]
    [MinLength(1, ErrorMessage = "At least one subject is required.")]
    public List<SubjectMarkDto> Subjects { get; set; } = [];
}
