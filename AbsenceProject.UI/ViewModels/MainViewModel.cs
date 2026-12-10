using System.ComponentModel;

namespace AbsenceProject.UI.ViewModels;

public class MainViewModel : ViewModelBase
{
    // Property used to change Views based on ViewModels
    private ViewModelBase _currentViewModel;
    public ViewModelBase CurrentViewModel
    {
        get => _currentViewModel;
        set
        {
            _currentViewModel = value;
            OnPropertyChanged();
        }
    }

    public MainViewModel()
    {
        //CurrentViewModel = new VIEWMODEL();
    }
}