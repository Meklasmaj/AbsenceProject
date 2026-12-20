using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using AbsenceProject.Core.Interfaces;
using AbsenceProject.Core.Models;
using AbsenceProject.Core.Services;
using AbsenceProject.UI.Services;

namespace AbsenceProject.UI.ViewModels;

public class StudentListViewModel : ViewModelBase
{
    private IStudentRepository _studentRepository;
    private IAttendanceRepository _attendanceRepository;

    private ObservableCollection<Student> _students = new ObservableCollection<Student>();
    public ObservableCollection<Student> Students
    {
        get => _students;
        set
        {
            _students = value;
            OnPropertyChanged();
        }
    }
    
    private Student _selectedStudent;
    public Student SelectedStudent
    {
        get => _selectedStudent;
        set
        {
            _selectedStudent = value;
            OnPropertyChanged();
            GoToStudent();
        }
    }
    
    public StudentListViewModel(IAttendanceRepository attendanceRepository, IStudentRepository studentRepository)
    {
        _attendanceRepository = attendanceRepository;
        _studentRepository = studentRepository;
        
        LoadAllStudents();
    }

    public void LoadAllStudents()
    {
        List<Student> students = _studentRepository.GetAll();
        
        foreach (var student in students)
        {
            Students.Add(student);
        }
    }
    
    public void GoToStudent()
    {
        App.NavigationService.NavigateTo(new StudentViewModel(SelectedStudent, _attendanceRepository, _studentRepository));
    }
}