using AbsenceProject.Core.Interfaces;
using AbsenceProject.Core.Models;
using AbsenceProject.Core.Services;

namespace AbsenceProject.UI.ViewModels;

public class StudentAbsenceOverviewViewModel : ViewModelBase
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
    
    private string _absenceBoxColor1 = Colors["PrimaryColor"];
    public string AbsenceBoxColor1
    {
        get => _absenceBoxColor1;
        set
        {
            _absenceBoxColor1 = value;
            OnPropertyChanged();
        }
    }
    
    private string _absenceBoxColor2 = Colors["PrimaryColor"];
    public string AbsenceBoxColor2
    {
        get => _absenceBoxColor2;
        set
        {
            _absenceBoxColor2 = value;
            OnPropertyChanged();
        }
    }
    
    private string _absenceBoxColor3 = Colors["PrimaryColor"];
    public string AbsenceBoxColor3
    {
        get => _absenceBoxColor3;
        set
        {
            _absenceBoxColor3 = value;
            OnPropertyChanged();
        }
    }
    
    private string _absenceBox1TextPrimary = Colors["PrimaryText"];
    public string AbsenceBox1TextPrimary
    {
        get => _absenceBox1TextPrimary;
        set
        {
            _absenceBox1TextPrimary = value;
            OnPropertyChanged();
        }
    }
    
    private string _absenceBox1TextSecondary = Colors["SecondaryText"];
    public string AbsenceBox1TextSecondary
    {
        get => _absenceBox1TextSecondary;
        set
        {
            _absenceBox1TextSecondary = value;
            OnPropertyChanged();
        }
    }
    
    private string _absenceBox1TextTertiary = Colors["TertiaryText"];
    public string AbsenceBox1TextTertiary
    {
        get => _absenceBox1TextTertiary;
        set
        {
            _absenceBox1TextTertiary = value;
            OnPropertyChanged();
        }
    }
    
    private string _absenceBox2TextPrimary = Colors["PrimaryText"];
    public string AbsenceBox2TextPrimary
    {
        get => _absenceBox2TextPrimary;
        set
        {
            _absenceBox2TextPrimary = value;
            OnPropertyChanged();
        }
    }
    
    private string _absenceBox2TextSecondary = Colors["SecondaryText"];
    public string AbsenceBox2TextSecondary
    {
        get => _absenceBox2TextSecondary;
        set
        {
            _absenceBox2TextSecondary = value;
            OnPropertyChanged();
        }
    }
    
    private string _absenceBox2TextTertiary = Colors["TertiaryText"];
    public string AbsenceBox2TextTertiary
    {
        get => _absenceBox2TextTertiary;
        set
        {
            _absenceBox2TextTertiary = value;
            OnPropertyChanged();
        }
    }
    
    private string _absenceBox3TextPrimary = Colors["PrimaryText"];
    public string AbsenceBox3TextPrimary
    {
        get => _absenceBox3TextPrimary;
        set
        {
            _absenceBox3TextPrimary = value;
            OnPropertyChanged();
        }
    }
    
    private string _absenceBox3TextSecondary = Colors["SecondaryText"];
    public string AbsenceBox3TextSecondary
    {
        get => _absenceBox3TextSecondary;
        set
        {
            _absenceBox3TextSecondary = value;
            OnPropertyChanged();
        }
    }
    
    private string _absenceBox3TextTertiary = Colors["TertiaryText"];
    public string AbsenceBox3TextTertiary
    {
        get => _absenceBox3TextTertiary;
        set
        {
            _absenceBox3TextTertiary = value;
            OnPropertyChanged();
        }
    }

    private string _accumulatedAbsence;
    public string AccumulatedAbsence
    {
        get => _accumulatedAbsence;
        set
        {
            if (int.TryParse(value, out int num))
            {
                if (num >= 15)
                {
                    AbsenceBoxColor1 = Colors["PrimaryRedColor"];
                    AbsenceBox1TextPrimary =  Colors["PrimaryRedText"];
                    AbsenceBox1TextSecondary =  Colors["SecondaryRedText"];
                    AbsenceBox1TextTertiary =  Colors["SecondaryRedText"];
                }
                _accumulatedAbsence = value;
                OnPropertyChanged();
            }
        }
    }
    
    private string _totalAbsence;
    public string TotalAbsence
    {
        get => _totalAbsence;
        set
        {
            if (int.TryParse(value, out int num))
            {
                if (num >= 15)
                {
                    AbsenceBoxColor2 = Colors["PrimaryRedColor"];
                    AbsenceBox2TextPrimary =  Colors["PrimaryRedText"];
                    AbsenceBox2TextSecondary =  Colors["SecondaryRedText"];
                    AbsenceBox2TextTertiary =  Colors["SecondaryRedText"];
                    AbsenceBoxColor3 = Colors["PrimaryRedColor"];
                    AbsenceBox3TextPrimary =  Colors["PrimaryRedText"];
                    AbsenceBox3TextSecondary =  Colors["SecondaryRedText"];
                    AbsenceBox3TextTertiary =  Colors["SecondaryRedText"];
                }
                _totalAbsence = value;
                OnPropertyChanged();
            }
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

    public StudentAbsenceOverviewViewModel(Student student, IAttendanceRepository attendanceRepository)
    {
        _attendanceRepository = attendanceRepository;
        SelectedStudent = student;
        
        GetAbsence();
    }
    
    public void GetAbsence()
    {
        // Sets absence value for top boxes
        DateOnly startDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
        DateOnly endDate = startDate;
        startDate = startDate.AddMonths(-4);
        (AccumulatedAbsence, TotalAbsence, AbsenceLessons) = AbsenceService.CalculateAbsence(
            SelectedStudent, startDate, endDate, _attendanceRepository);
    }
}