using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AbsenceProject.UI.ViewModels;

public abstract class ViewModelBase : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    
    //[CallerMemberName] = indsætter automatisk navnet på property
    protected void OnPropertyChanged([CallerMemberName] string Name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(Name));
    }
    
    private static Dictionary<string, string> _colors = new Dictionary<string, string>() 
        {
            {"BackgroundColor", "#ff0000"},
            {"PrimaryText", "#ffffff"},
            {"SecondaryText", "#ffffff"},
            {"TertiaryText", "#ffffff"},
            {"BorderColor",""},
            {"PrimaryColor",""},
            {"HintColor",""},
            {"PrimaryRedColor",""},
            {"PrimaryBlueColor",""},
            {"PrimaryRedText",""},
            {"SecondaryRedText",""},
            {"PrimaryGreenText",""}
        };

    public static Dictionary<string, string> Colors
    {
        get => _colors;
    }
}