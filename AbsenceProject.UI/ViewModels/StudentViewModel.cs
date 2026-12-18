using System.Windows;
using AbsenceProject.Core.Interfaces;
using AbsenceProject.Core.Models;
using AbsenceProject.Core.Services;

namespace AbsenceProject.UI.ViewModels;

public class StudentViewModel : ViewModelBase
{
    private AbsenceService _absenceService;
    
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
    
    private string absenceBoxColor1 = Colors["PrimaryColor"];
    public string AbsenceBoxColor1
    {
        get => absenceBoxColor1;
        set
        {
            absenceBoxColor1 = value;
            OnPropertyChanged();
        }
    }
    
    private string absenceBoxColor2 = Colors["PrimaryColor"];
    public string AbsenceBoxColor2
    {
        get => absenceBoxColor2;
        set
        {
            absenceBoxColor2 = value;
            OnPropertyChanged();
        }
    }
    
    private string absenceBoxColor3 = Colors["PrimaryColor"];
    public string AbsenceBoxColor3
    {
        get => absenceBoxColor3;
        set
        {
            absenceBoxColor3 = value;
            OnPropertyChanged();
        }
    }

    private string _accumulatedAbsence;
    public string AccumulatedAbsence
    {
        get => _accumulatedAbsence;
        set
        {
            if (int.Parse(value) >= 15)
            {
                absenceBoxColor1 = Colors["PrimaryRedColor"];
            }
            _accumulatedAbsence = value;
            OnPropertyChanged();
        }
    }
    
    private string _totalAbsence;
    public string TotalAbsence
    {
        get => _totalAbsence;
        set
        {
            if (int.Parse(value) >= 15)
            {
                absenceBoxColor2 = Colors["PrimaryRedColor"];
                absenceBoxColor3 = Colors["PrimaryRedColor"];
            }
            _totalAbsence = value;
            OnPropertyChanged();
        }
    }

    private string _absenceLessons;
    public string AbsenceLessons
    {
        get => _absenceLessons;
        set
        {
            _absenceLessons = value;
            OnPropertyChanged();
        }
    }

    public StudentViewModel(Student student, AbsenceService absenceService)
    {
        SelectedStudent = student;
        _absenceService = absenceService;
        
        GetAbsence();
    }

    public void GetAbsence()
    {
        DateOnly startDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
        DateOnly endDate = startDate;
        startDate = startDate.AddMonths(-4);
        (AccumulatedAbsence, TotalAbsence, AbsenceLessons) = _absenceService.CalculateAbsence(
            SelectedStudent, startDate, endDate);
    }
}