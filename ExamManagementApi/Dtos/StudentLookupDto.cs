namespace ExamManagementApi.Dtos;

public sealed record StudentLookupDto(
    int StudentId,
    string StudentName,
    string Mail);
