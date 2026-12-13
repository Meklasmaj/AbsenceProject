using System.Net.NetworkInformation;

namespace AbsenceProject.Core.Models
{
    public class Submission
    {
        // Private variabler til at holde styr på SubmissionId, StudentId, AssignmentId og Status
        private readonly int _submissionId;
        private readonly Student _student;
        private readonly Assignment _assignment;
        private SubmissionStatus _status;

        // Constructor til at initialisere en Submission med et submissionId, studentId, assignmentId og status
        public Submission(int submissionId, Student student, Assignment assignment, SubmissionStatus status)
        {
            _submissionId = submissionId;
            _student = student;
            _assignment = assignment;
            Status = status;
        }

        // Properties til at få adgang til variablerne
        public int SubmissionId => _submissionId;
        public Student Student => _student;
        public Assignment Assignment => _assignment;
        public SubmissionStatus Status
        {
            get => _status;
            set => _status = value;
        }
    }
}
