namespace ExamManagementApi.Dtos;

public sealed class ExamResultDto
{
    public int MasterId { get; init; }
    public int StudentId { get; init; }
    public string StudentName { get; init; } = string.Empty;
    public string StudentMail { get; init; } = string.Empty;
    public int ExamYear { get; init; }
    public int TotalMark { get; init; }
    public string PassOrFail { get; init; } = string.Empty;
    public DateTime CreateTime { get; init; }
    public List<ExamSubjectResultDto> Subjects { get; init; } = [];
}

public sealed class ExamSubjectResultDto
{
    public int DtlsId { get; init; }
    public int SubjectId { get; init; }
    public string SubjectName { get; init; } = string.Empty;
    public int Marks { get; init; }
}
