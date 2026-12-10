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
}