using System.Net.NetworkInformation;

namespace AbsenceProject.Core.Models
{
    public class Delivery
    {
        // Private variabler til at holde styr på DeliveryId, StudentId, AssignmentId og Status
        private readonly int _deliveryId;
        private readonly int _studentId;
        private readonly int _assignmentId;
        private DeliveryStatus _status;

        // Constructor til at initialisere en Delivery med et deliveryId, studentId, assignmentId og status
        public Delivery(int deliveryId, int studentId, int assignmentId, DeliveryStatus status)
        {
            _deliveryId = deliveryId;
            _studentId = studentId;
            _assignmentId = assignmentId;
            _status = status;
        }

        // Properties til at få adgang til variablerne
        public int DeliveryId => _deliveryId;
        public int StudentId => _studentId;
        public int AssignmentId => _assignmentId;
        public DeliveryStatus Status
        {
            get => _status;
            set => _status = value;
        }
    }
}
