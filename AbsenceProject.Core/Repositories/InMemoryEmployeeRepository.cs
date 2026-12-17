using AbsenceProject.Core.Interfaces;
using AbsenceProject.Core.Models;

namespace AbsenceProject.Core.Repositories
{
    // Lader som om, en bestemt medarbejder er logget ind, fx til unit tests
    public class InMemoryEmployeeRepository : IEmployeeRepository
    {
        private readonly Employee? _currentEmployee;

        // currentEmployee er den "indloggede" medarbejder. null = en bruger, der ikke er medarbejder
        public InMemoryEmployeeRepository(Employee? currentEmployee)
        {
            _currentEmployee = currentEmployee;
        }

        public Employee? GetCurrentEmployee()
        {
            return _currentEmployee;
        }
    }
}
