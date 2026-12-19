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
            if (int.Parse(value) >= 15)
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
    
    private string _totalAbsence;
    public string TotalAbsence
    {
        get => _totalAbsence;
        set
        {
            if (int.Parse(value) >= 15)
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

    public StudentViewModel(Student student, AbsenceService absenceService)
    {
        SelectedStudent = student;
        _absenceService = absenceService;
        
        GetAbsence();
    }

    public void GetAbsence()
    {
        // Sets absence value for top boxes
        DateOnly startDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
        DateOnly endDate = startDate;
        startDate = startDate.AddMonths(-4);
        (AccumulatedAbsence, TotalAbsence, AbsenceLessons) = _absenceService.CalculateAbsence(
            SelectedStudent, startDate, endDate);

        // Sets absence value for week boxes
        DateOnly weekStart = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
        weekStart = weekStart.AddDays(7 - weekStart.Day);
        DateOnly weekEnd = weekStart.AddDays(6);

        WeekBox1Absence = _absenceService.CalculateWeeklyAbsence(SelectedStudent, weekStart, weekEnd);
        Week1BoxHeight = int.Parse(WeekBox1Absence) * 10;
        
        weekStart = weekStart.AddDays(-7);
        weekEnd = weekEnd.AddDays(-7);
        WeekBox2Absence = _absenceService.CalculateWeeklyAbsence(SelectedStudent, weekStart, weekEnd);
        Week2BoxHeight = int.Parse(WeekBox2Absence) * 10;
        
        weekStart = weekStart.AddDays(-7);
        weekEnd = weekEnd.AddDays(-7);
        WeekBox3Absence = _absenceService.CalculateWeeklyAbsence(SelectedStudent, weekStart, weekEnd);
        Week3BoxHeight = int.Parse(WeekBox3Absence) * 10;
        
        weekStart = weekStart.AddDays(-7);
        weekEnd = weekEnd.AddDays(-7);
        WeekBox4Absence = _absenceService.CalculateWeeklyAbsence(SelectedStudent, weekStart, weekEnd);
        Week4BoxHeight = int.Parse(WeekBox4Absence) * 10;
        
        weekStart = weekStart.AddDays(-7);
        weekEnd = weekEnd.AddDays(-7);
        WeekBox5Absence = _absenceService.CalculateWeeklyAbsence(SelectedStudent, weekStart, weekEnd);
        Week5BoxHeight = int.Parse(WeekBox5Absence) * 10;
        
        weekStart = weekStart.AddDays(-7);
        weekEnd = weekEnd.AddDays(-7);
        WeekBox6Absence = _absenceService.CalculateWeeklyAbsence(SelectedStudent, weekStart, weekEnd);
        Week6BoxHeight = int.Parse(WeekBox6Absence) * 10;
    }
}