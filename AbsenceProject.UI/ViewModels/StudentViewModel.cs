using AbsenceProject.Core.Models;

namespace AbsenceProject.UI.ViewModels;

public class StudentViewModel : ViewModelBase
{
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

    public StudentViewModel(Student student)
    {
        SelectedStudent = student;
    }
}