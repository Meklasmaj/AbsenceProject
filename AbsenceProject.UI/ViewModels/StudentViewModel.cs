using System.Globalization;
using System.Windows;
using AbsenceProject.Core.Interfaces;
using AbsenceProject.Core.Models;
using AbsenceProject.Core.Services;

namespace AbsenceProject.UI.ViewModels;

public class StudentViewModel : ViewModelBase
{
    private AbsenceService _absenceService;
    private static Calendar _calendar = CultureInfo.InvariantCulture.Calendar;
    
    private Student _selectedStudent;
    public Student SelectedStudent
    {
        get => _selectedStudent;
        set
        {
            _selectedStudent = value;
            OnPropertyChanged();
        }
    }
    
    private StudentAbsenceOverviewViewModel _studentOverviewViewModel;
    public StudentAbsenceOverviewViewModel StudentOverviewViewModel
    {
        get => _studentOverviewViewModel;
        set
        {
            _studentOverviewViewModel = value;
            OnPropertyChanged();
        }
    }
    
    private WeeklyAbsenceBoxViewModel _weeklyAbsenceViewModel;
    public WeeklyAbsenceBoxViewModel WeeklyAbsenceViewModel
    {
        get => _weeklyAbsenceViewModel;
        set
        {
            _weeklyAbsenceViewModel = value;
            OnPropertyChanged();
        }
    }

    public StudentViewModel(Student student, AbsenceService absenceService)
    {
        SelectedStudent = student;
        _absenceService = absenceService;
        
        WeeklyAbsenceViewModel = new WeeklyAbsenceBoxViewModel(student, absenceService);
        StudentOverviewViewModel = new StudentAbsenceOverviewViewModel(student, absenceService);
    }
}