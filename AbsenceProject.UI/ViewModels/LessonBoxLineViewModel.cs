using AbsenceProject.Core.Interfaces;
using AbsenceProject.Core.Models;
using AbsenceProject.Core.Services;

namespace AbsenceProject.UI.ViewModels;

public class LessonBoxLineViewModel : ViewModelBase
{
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
    
    private Dictionary<string, string> _row1 = new Dictionary<string, string>()
    {
        {"Date", "0"},
        {"Lesson", "0"},
        {"Subject", "0"},
        {"Type", "0"},
        {"TypeColor", Colors["PrimaryText"]}
    };
    public Dictionary<string, string> Row1
    {
        get => _row1;
        set
        {
            _row1 = value;
            OnPropertyChanged();
        }
    }
    
    public LessonBoxLineViewModel(Student student, IAttendanceRepository attendanceRepository, int index)
    {
        SelectedStudent = student;
        _attendanceRepository = attendanceRepository;

        GetLessons(index);
    }

    public void GetLessons(int index)
    {
        (Row1["Date"], Row1["Lesson"], Row1["Subject"], Row1["Type"]) =
            AbsenceService.FetchLessonDetails(SelectedStudent, index, _attendanceRepository);
        Row1["TypeColor"] = Row1["Type"] == "Fravær" ? Colors["PrimaryRedText"] : Colors["PrimaryGreenText"];
    }
}