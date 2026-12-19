using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using AbsenceProject.Core.Interfaces;
using AbsenceProject.Core.Models;
using AbsenceProject.Core.Repositories;
using AbsenceProject.Core.Services;
using AbsenceProject.UI.Services;

namespace AbsenceProject.UI.ViewModels;

public class NavigationBarViewModel : ViewModelBase
{
    private static InMemoryAttendanceRepository _attendanceRepository = new InMemoryAttendanceRepository();
    private static InMemoryStudentRepository _studentRepository = new InMemoryStudentRepository(_attendanceRepository);
    private static AbsenceService _absenceService = new AbsenceService(_studentRepository, _attendanceRepository);

    // Button colors is the background color of the button
    private string _button1Color = Colors["PrimaryColor"];
    public string Button1Color
    {
        get => _button1Color;
        set
        {
            _button1Color = value;
            OnPropertyChanged();
        }
    }
    
    private string _button2Color = Colors["PrimaryColor"];
    public string Button2Color
    {
        get => _button2Color;
        set
        {
            _button2Color = value;
            OnPropertyChanged();
        }
    }
    
    private string _button3Color = Colors["PrimaryColor"];
    public string Button3Color
    {
        get => _button3Color;
        set
        {
            _button3Color = value;
            OnPropertyChanged();
        }
    }
    
    private string _button4Color = Colors["PrimaryColor"];
    public string Button4Color
    {
        get => _button4Color;
        set
        {
            _button4Color = value;
            OnPropertyChanged();
        }
    }
    
    private string _button5Color = Colors["PrimaryColor"];
    public string Button5Color
    {
        get => _button5Color;
        set
        {
            _button5Color = value;
            OnPropertyChanged();
        }
    }
    
    // LoggedInEmployee used for showing name in bar
    private Employee _loggedInEmployee;
    public Employee LoggedInEmployee
    {
        get => _loggedInEmployee;
        set
        {
            _loggedInEmployee = value;
            OnPropertyChanged();
        }
    }

    public RelayCommand NavigateStudentCommand { get; set; }

    public NavigationBarViewModel()
    {
        NavigateStudentCommand = new RelayCommand(NavigateStudent);
        InMemoryTestData.Fill(_studentRepository, _attendanceRepository);
    }

    // Switches current view
    // Should switch to StudentListView, but this is placeholder for now.
    public void NavigateStudent(object parameter)
    {
        // Sending a placeholder student since we should get this information from StudentListView
        App.NavigationService.NavigateTo(
            new StudentListViewModel(_absenceService, _studentRepository.GetAll().ToList()));
        ResetColors();
        Button2Color = Colors["HintBlueColor"];
    }

    // Sets background color of all buttons back to normal
    public void ResetColors()
    {
        Button1Color = Colors["PrimaryColor"];
        Button2Color = Colors["PrimaryColor"];
        Button3Color = Colors["PrimaryColor"];
        Button4Color = Colors["PrimaryColor"];
        Button5Color = Colors["PrimaryColor"];
    }
}