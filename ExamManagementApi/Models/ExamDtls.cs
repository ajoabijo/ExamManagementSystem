namespace ExamManagementApi.Models;

public sealed class ExamDtls
{
    public int DtlsId { get; set; }
    public int MasterId { get; set; }
    public int SubjectId { get; set; }
    public int Marks { get; set; }

    public ExamMaster ExamMaster { get; set; } = null!;
    public SubjectMst Subject { get; set; } = null!;
}
