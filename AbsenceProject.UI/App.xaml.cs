using AbsenceProject.Core;
using Microsoft.Extensions.Configuration;
using System.Configuration;
using System.Data;
using System.IO;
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

    // Forbindelsen til databasen fra appsettings.json. Bruges, når de database-repositories oprettes
    public static string ConnectionString { get; private set; } = string.Empty;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        /*var connectionString = ReadConnectionString();
        if (connectionString == null)
        {
            Shutdown(); // Programmet kan ikke bruges uden en database
            return;
        }
        ConnectionString = connectionString;*/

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

    // Læser forbindelsesstrengen "AbsenceDB" fra appsettings.json i den mappe, programmet kører fra.
    // Viser en fejlbesked og returnerer null, hvis filen eller forbindelsesstrengen mangler
    /* private static string? ReadConnectionString()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(path))
        {
            MessageBox.Show("Filen appsettings.json mangler. Kopiér appsettings.example.json til appsettings.json " +
                "i mappen AbsenceProject.UI, og byg programmet igen. Se README.md.",
                "Fejl i opsætningen", MessageBoxButton.OK, MessageBoxImage.Error);
            return null;
        }

        var configuration = new ConfigurationBuilder()
            .AddJsonFile(path)
            .Build();

        var connectionString = configuration.GetConnectionString("AbsenceDB"); // Læser "ConnectionStrings": { "AbsenceDB": ... }
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            MessageBox.Show("appsettings.json indeholder ingen forbindelsesstreng med navnet \"AbsenceDB\". Se README.md.",
                "Fejl i opsætningen", MessageBoxButton.OK, MessageBoxImage.Error);
            return null;
        }

        return connectionString;
    }*/
}