using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using AbsenceProject.Core.Models;
using AbsenceProject.UI.Services;

namespace AbsenceProject.UI.ViewModels;

public class NavigationBarViewModel : ViewModelBase
{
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
    }

    // Switches current view
    // Should switch to StudentListView, but this is placeholder for now.
    public void NavigateStudent(object parameter)
    {
        // Sending a placeholder student since we should get this information from StudentListView
        App.NavigationService.NavigateTo(new StudentViewModel(new Student("Mads", "Nielsen", 2,
            new SchoolClass(2, "2.b", 2025, new Education(2, "Matematik",
                new DateOnly(2025, 12, 12), new DateOnly(2025, 12, 12))))));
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