using AbsenceProject.Core.Models;

namespace AbsenceProject.Core.Interfaces
{
    // Arver ikke fra IGenericRepository. Medarbejdere oprettes af en administrator, og programmet skal kun
    // vide, hvem der er logget ind
    public interface IEmployeeRepository
    {
        // Den indloggede medarbejder. null, hvis loginet ikke er en medarbejder, fx en Windows-bruger
        Employee? GetCurrentEmployee();
    }
}
