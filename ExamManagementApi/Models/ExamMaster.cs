namespace ExamManagementApi.Models;

public sealed class ExamMaster
{
    public int MasterId { get; set; }
    public int StudentId { get; set; }
    public int ExamYear { get; set; }
    public int TotalMark { get; set; }
    public string PassOrFail { get; set; } = "FAIL";
    public DateTime CreateTime { get; set; }

    public StudentMst Student { get; set; } = null!;
    public ICollection<ExamDtls> Details { get; set; } = new List<ExamDtls>();
}
