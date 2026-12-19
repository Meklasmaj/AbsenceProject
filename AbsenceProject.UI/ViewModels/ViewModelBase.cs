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
            {"BackgroundColor", "#f3f4f6"},
            {"PrimaryText", "#1f2328"},
            {"SecondaryText", "#69707b"},
            {"TertiaryText", "#8b919b"},
            {"BorderColor","#e2e4e8"},
            {"PrimaryColor","#ffffff"},
            {"HintColor","#e2e4e8"},
            {"SelectedColor", "#e6f1fb"},
            {"PrimaryRedColor","#fcebeb"},
            {"PrimaryBlueColor","#378add"},
            {"HintBlueColor", "#85b7eb"},
            {"PrimaryRedText","#791f1f"},
            {"SecondaryRedText","#791f1f"},
            {"PrimaryGreenText","#27500a"}
        };

    public static Dictionary<string, string> Colors
    {
        get => _colors;
    }
}