using System.Net.NetworkInformation;

namespace AbsenceProject.Core.Models
{
    public class Submission
    {
        // Private variabler til at holde styr på SubmissionId, StudentId, AssignmentId og Status
        private readonly int _submissionId;
        private readonly int _studentId;
        private readonly int _assignmentId;
        private SubmissionStatus _status;

        // Constructor til at initialisere en Submission med et submissionId, studentId, assignmentId og status
        public Submission(int submissionId, int studentId, int assignmentId, SubmissionStatus status)
        {
            _submissionId = submissionId;
            _studentId = studentId;
            _assignmentId = assignmentId;
            _status = status;
        }

        // Properties til at få adgang til variablerne
        public int SubmissionId => _submissionId;
        public int StudentId => _studentId;
        public int AssignmentId => _assignmentId;
        public SubmissionStatus Status
        {
            get => _status;
            set => _status = value;
        }
    }
}
