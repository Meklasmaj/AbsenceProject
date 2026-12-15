using AbsenceProject.UI;
using AbsenceProject.UI.ViewModels;

namespace AbsenceProject.Test;

[TestClass]
public sealed class UITests
{
    [TestMethod]
    public void NavigationBarViewModel_RelayCommand_ActivatesTheCommandCorrectly()
    {
        NavigationBarViewModel viewModel = new NavigationBarViewModel();
        
        Assert.IsTrue(viewModel.Button2Color == viewModel.Button1Color);
        
        viewModel.NavigateStudentCommand.Execute(null);
        
        Assert.IsTrue(viewModel.Button2Color != viewModel.Button1Color);
    }
}