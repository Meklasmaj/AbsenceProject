using System.Globalization;
using System.Windows;
using System.Windows.Input;
using AbsenceProject.Core.Interfaces;
using AbsenceProject.Core.Models;
using AbsenceProject.Core.Services;
using AbsenceProject.UI.Services;

namespace AbsenceProject.UI.ViewModels;

public class StudentViewModel : ViewModelBase
{
    private static Calendar _calendar = CultureInfo.InvariantCulture.Calendar;
    private IStudentRepository _studentRepository;
    private IAttendanceRepository _attendanceRepository;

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
    
    private LessonBoxLineViewModel _lessonBoxLineViewModel1;
    public LessonBoxLineViewModel LessonBoxLineViewModel1
    {
        get => _lessonBoxLineViewModel1;
        set
        {
            _lessonBoxLineViewModel1 = value;
            OnPropertyChanged();
        }
    }
    
    private LessonBoxLineViewModel _lessonBoxLineViewModel2;
    public LessonBoxLineViewModel LessonBoxLineViewModel2
    {
        get => _lessonBoxLineViewModel2;
        set
        {
            _lessonBoxLineViewModel2 = value;
            OnPropertyChanged();
        }
    }
    
    private LessonBoxLineViewModel _lessonBoxLineViewModel3;
    public LessonBoxLineViewModel LessonBoxLineViewModel3
    {
        get => _lessonBoxLineViewModel3;
        set
        {
            _lessonBoxLineViewModel3 = value;
            OnPropertyChanged();
        }
    }
    
    private LessonBoxLineViewModel _lessonBoxLineViewModel4;
    public LessonBoxLineViewModel LessonBoxLineViewModel4
    {
        get => _lessonBoxLineViewModel4;
        set
        {
            _lessonBoxLineViewModel4 = value;
            OnPropertyChanged();
        }
    }
    
    public ICommand GoBackCommand { get; set; }

    public StudentViewModel(Student student, IAttendanceRepository attendanceRepository, IStudentRepository studentRepository)
    {
        GoBackCommand = new RelayCommand(GoBack);
        
        _studentRepository = studentRepository;
        _attendanceRepository = attendanceRepository;
        SelectedStudent = student;
        
        WeeklyAbsenceViewModel = new WeeklyAbsenceBoxViewModel(student, _attendanceRepository);
        StudentOverviewViewModel = new StudentAbsenceOverviewViewModel(student, _attendanceRepository);
        LessonBoxLineViewModel1 = new LessonBoxLineViewModel(student, _attendanceRepository, 0);
        LessonBoxLineViewModel2 = new LessonBoxLineViewModel(student, _attendanceRepository, 1);
        LessonBoxLineViewModel3 = new LessonBoxLineViewModel(student, _attendanceRepository, 2);
        LessonBoxLineViewModel4 = new LessonBoxLineViewModel(student, _attendanceRepository, 3);
    }

    public void GoBack(object? parameter)
    {
        App.NavigationService.NavigateTo(new StudentListViewModel(_attendanceRepository, _studentRepository));
    }
}