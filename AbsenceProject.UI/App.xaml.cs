using AbsenceProject.Core;
using Microsoft.Extensions.Configuration;
using System.Configuration;
using System.Data;
using System.Windows;
using AbsenceProject.UI.Services;
using AbsenceProject.UI.ViewModels;

namespace AbsenceProject.UI;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    public static MainViewModel _mainViewModel = new MainViewModel();
    public static NavigationService NavigationService = new NavigationService(_mainViewModel);
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        /* Oprettelse af InMemory-repos:
        var attendances = new InMemoryAttendanceRepository();
        var students = new InMemoryStudentRepository(attendances);
        InMemoryTestData.Fill(students, attendances); */
        
        // Creating new Window
        var mainWindow = new MainWindow()
        {
            // Setting DataContext to MainViewModel
            DataContext = _mainViewModel
        };

        // Opens new Window
        mainWindow.Show(); 
    }
}