using AbsenceProject.Core.Interfaces;
using AbsenceProject.Core.Models;
using AbsenceProject.Core.Repositories;
using AbsenceProject.UI;
using AbsenceProject.UI.ViewModels;

namespace AbsenceProject.Test;

[TestClass]
public sealed class UITests
{
    [TestMethod]
    public void NavigationBarViewModel_RelayCommand_ActivatesTheCommandCorrectly()
    {
        NavigationBarViewModel viewModel = new NavigationBarViewModel();
        
        Assert.IsTrue(viewModel.Button2Color == viewModel.Button1Color);
        
        viewModel.NavigateStudentCommand.Execute(null);
        
        Assert.IsTrue(viewModel.Button2Color != viewModel.Button1Color);
    }
    
    [TestMethod]
    public void StudentAbsenceOverviewViewModel_GetAbsence_ReturnsCorrectAbsence()
    {
        InMemoryAttendanceRepository attendanceRepository = new InMemoryAttendanceRepository();
        InMemoryStudentRepository studentRepository = new InMemoryStudentRepository(attendanceRepository);
        InMemoryTestData.Fill(studentRepository, attendanceRepository);
        StudentAbsenceOverviewViewModel viewModel = 
            new StudentAbsenceOverviewViewModel(studentRepository.GetAll()[0] , attendanceRepository);
        
        viewModel.GetAbsence();
        Assert.AreNotEqual(0, double.Parse(viewModel.TotalAbsence));
    }
}