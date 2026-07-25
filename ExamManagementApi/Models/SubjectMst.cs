using System.ComponentModel.DataAnnotations;

namespace ExamManagementApi.Models;

public sealed class SubjectMst
{
    public int SubjectId { get; set; }

    [Required]
    [StringLength(150)]
    public string SubjectName { get; set; } = string.Empty;

    public ICollection<ExamDtls> ExamDetails { get; set; } = new List<ExamDtls>();
}
