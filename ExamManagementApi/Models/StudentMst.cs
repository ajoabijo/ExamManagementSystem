using System.ComponentModel.DataAnnotations;

namespace ExamManagementApi.Models;

public sealed class StudentMst
{
    public int StudentId { get; set; }

    [Required]
    [StringLength(250, MinimumLength = 5)]
    public string StudentName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(320)]
    public string Mail { get; set; } = string.Empty;

    public ICollection<ExamMaster> Exams { get; set; } = new List<ExamMaster>();
}
