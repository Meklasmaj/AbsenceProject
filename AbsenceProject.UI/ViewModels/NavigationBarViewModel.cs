using System.Windows.Media;

namespace AbsenceProject.UI.ViewModels;

public class NavigationBarViewModel : ViewModelBase
{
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
}