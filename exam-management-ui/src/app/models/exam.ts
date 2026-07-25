export interface SubjectMarkRequest {
  subjectId: number;
  marks: number;
}

export interface ExamCreateRequest {
  studentId: number;
  examYear: number;
  subjects: SubjectMarkRequest[];
}

export interface ExamSubjectResult {
  dtlsId: number;
  subjectId: number;
  subjectName: string;
  marks: number;
}

export interface ExamResult {
  masterId: number;
  studentId: number;
  studentName: string;
  studentMail: string;
  examYear: number;
  totalMark: number;
  passOrFail: 'PASS' | 'FAIL';
  createTime: string;
  subjects: ExamSubjectResult[];
}
