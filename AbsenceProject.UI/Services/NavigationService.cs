using AbsenceProject.UI.ViewModels;

namespace AbsenceProject.UI.Services;

public class NavigationService
{
    private readonly MainViewModel _mainViewModel;

    public NavigationService(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    // Sets CurrentViewModel to the new viewmodel, paired with a view.
    public void NavigateTo(ViewModelBase viewModel)
    {
        _mainViewModel.CurrentViewModel = viewModel;
    }
}