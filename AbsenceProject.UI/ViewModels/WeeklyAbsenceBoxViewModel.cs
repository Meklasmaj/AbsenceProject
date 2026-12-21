using System.Globalization;
using AbsenceProject.Core.Interfaces;
using AbsenceProject.Core.Models;
using AbsenceProject.Core.Services;

namespace AbsenceProject.UI.ViewModels;

public class WeeklyAbsenceBoxViewModel : ViewModelBase
{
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
    private IAttendanceRepository _attendanceRepository;

    private int _week1BoxHeight = 74;
    public int Week1BoxHeight
    {
        get => _week1BoxHeight;
        set
        {
            _week1BoxHeight = value;
            OnPropertyChanged();
        }
    }
    
    private int _week2BoxHeight = 52;
    public int Week2BoxHeight
    {
        get => _week2BoxHeight;
        set
        {
            _week2BoxHeight = value;
            OnPropertyChanged();
        }
    }
    
    private int _week3BoxHeight = 21;
    public int Week3BoxHeight
    {
        get => _week3BoxHeight;
        set
        {
            _week3BoxHeight = value;
            OnPropertyChanged();
        }
    }
    
    private int _week4BoxHeight = 10;
    public int Week4BoxHeight
    {
        get => _week4BoxHeight;
        set
        {
            _week4BoxHeight = value;
            OnPropertyChanged();
        }
    }
    
    private int _week5BoxHeight = 15;
    public int Week5BoxHeight
    {
        get => _week5BoxHeight;
        set
        {
            _week5BoxHeight = value;
            OnPropertyChanged();
        }
    }
    
    private int _week6BoxHeight = 27;
    public int Week6BoxHeight
    {
        get => _week6BoxHeight;
        set
        {
            _week6BoxHeight = value;
            OnPropertyChanged();
        }
    }
    
    private string _weekBox1Absence = 0.ToString();
    public string WeekBox1Absence
    {
        get => _weekBox1Absence;
        set
        {
            _weekBox1Absence = value;
            OnPropertyChanged();
        }
    }
    
    private string _weekBox2Absence = 0.ToString();
    public string WeekBox2Absence
    {
        get => _weekBox2Absence;
        set
        {
            _weekBox2Absence = value;
            OnPropertyChanged();
        }
    }
    
    private string _weekBox3Absence = 0.ToString();
    public string WeekBox3Absence
    {
        get => _weekBox3Absence;
        set
        {
            _weekBox3Absence = value;
            OnPropertyChanged();
        }
    }
    
    private string _weekBox4Absence = 0.ToString();
    public string WeekBox4Absence
    {
        get => _weekBox4Absence;
        set
        {
            _weekBox4Absence = value;
            OnPropertyChanged();
        }
    }
    
    private string _weekBox5Absence = 0.ToString();
    public string WeekBox5Absence
    {
        get => _weekBox5Absence;
        set
        {
            _weekBox5Absence = value;
            OnPropertyChanged();
        }
    }
    
    private string _weekBox6Absence = 0.ToString();
    public string WeekBox6Absence
    {
        get => _weekBox6Absence;
        set
        {
            _weekBox6Absence = value;
            OnPropertyChanged();
        }
    }
    
    private string _weekBox1Num = _calendar.GetWeekOfYear(DateTime.Now.AddDays(-35),
        CalendarWeekRule.FirstDay, DayOfWeek.Monday).ToString();
    public string WeekBox1Num
    {
        get => _weekBox1Num;
        set
        {
            _weekBox1Num = value;
            OnPropertyChanged();
        }
    }
    
    private string _weekBox2Num = _calendar.GetWeekOfYear(DateTime.Now.AddDays(-28),
        CalendarWeekRule.FirstDay, DayOfWeek.Monday).ToString();
    public string WeekBox2Num
    {
        get => _weekBox2Num;
        set
        {
            _weekBox2Num = value;
            OnPropertyChanged();
        }
    }
    
    private string _weekBox3Num = _calendar.GetWeekOfYear(DateTime.Now.AddDays(-21),
        CalendarWeekRule.FirstDay, DayOfWeek.Monday).ToString();
    public string WeekBox3Num
    {
        get => _weekBox3Num;
        set
        {
            _weekBox3Num = value;
            OnPropertyChanged();
        }
    }
    
    private string _weekBox4Num = _calendar.GetWeekOfYear(DateTime.Now.AddDays(-14),
        CalendarWeekRule.FirstDay, DayOfWeek.Monday).ToString();
    public string WeekBox4Num
    {
        get => _weekBox4Num;
        set
        {
            _weekBox4Num = value;
            OnPropertyChanged();
        }
    }
    
    private string _weekBox5Num = _calendar.GetWeekOfYear(DateTime.Now.AddDays(-7),
        CalendarWeekRule.FirstDay, DayOfWeek.Monday).ToString();
    public string WeekBox5Num
    {
        get => _weekBox5Num;
        set
        {
            _weekBox5Num = value;
            OnPropertyChanged();
        }
    }

    private string _weekBox6Num = _calendar.GetWeekOfYear(DateTime.Now,
        CalendarWeekRule.FirstDay, DayOfWeek.Monday).ToString();
    public string WeekBox6Num
    {
        get => _weekBox6Num;
        set
        {
            _weekBox6Num = value;
            OnPropertyChanged();
        }
    }

    public WeeklyAbsenceBoxViewModel(Student student, IAttendanceRepository attendanceRepository)
    {
        SelectedStudent = student;
        _attendanceRepository = attendanceRepository;
        
        GetAbsence();
    }

    public void GetAbsence()
    {
        int heightMultiplier = 3;
        
        // Sets absence value for week boxes
        DateOnly weekStart = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
        weekStart = weekStart.AddDays(7 - _calendar.GetDayOfWeek(DateTime.Now).GetHashCode());
        DateOnly weekEnd = weekStart.AddDays(6);

        WeekBox6Absence = AbsenceService.CalculateWeeklyAbsence(SelectedStudent, weekStart, weekEnd, _attendanceRepository);
        Week6BoxHeight = int.Parse(WeekBox6Absence) * heightMultiplier;
        
        weekStart = weekStart.AddDays(-7);
        weekEnd = weekEnd.AddDays(-7);
        WeekBox5Absence = AbsenceService.CalculateWeeklyAbsence(SelectedStudent, weekStart, weekEnd, _attendanceRepository);
        Week5BoxHeight = int.Parse(WeekBox5Absence) * heightMultiplier;
        
        weekStart = weekStart.AddDays(-7);
        weekEnd = weekEnd.AddDays(-7);
        WeekBox4Absence = AbsenceService.CalculateWeeklyAbsence(SelectedStudent, weekStart, weekEnd, _attendanceRepository);
        Week4BoxHeight = int.Parse(WeekBox4Absence) * heightMultiplier;
        
        weekStart = weekStart.AddDays(-7);
        weekEnd = weekEnd.AddDays(-7);
        WeekBox3Absence = AbsenceService.CalculateWeeklyAbsence(SelectedStudent, weekStart, weekEnd, _attendanceRepository);
        Week3BoxHeight = int.Parse(WeekBox3Absence) * heightMultiplier;
        
        weekStart = weekStart.AddDays(-7);
        weekEnd = weekEnd.AddDays(-7);
        WeekBox2Absence = AbsenceService.CalculateWeeklyAbsence(SelectedStudent, weekStart, weekEnd, _attendanceRepository);
        Week2BoxHeight = int.Parse(WeekBox2Absence) * heightMultiplier;
        
        weekStart = weekStart.AddDays(-7);
        weekEnd = weekEnd.AddDays(-7);
        WeekBox1Absence = AbsenceService.CalculateWeeklyAbsence(SelectedStudent, weekStart, weekEnd, _attendanceRepository);
        Week1BoxHeight = int.Parse(WeekBox1Absence) * heightMultiplier;
    }
}