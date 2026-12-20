using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using AbsenceProject.Core.Interfaces;
using AbsenceProject.Core.Models;
using AbsenceProject.Core.Repositories;
using AbsenceProject.Core.Services;
using AbsenceProject.UI.Services;
using Microsoft.Extensions.Configuration;

namespace AbsenceProject.UI.ViewModels;

public class NavigationBarViewModel : ViewModelBase
{
    private static IAttendanceRepository _attendanceRepository;
    private static IStudentRepository _studentRepository;
    private static AbsenceService _absenceService;
    
    // Forbindelsen til databasen fra appsettings.json. Bruges, når de database-repositories oprettes
    public static string ConnectionString { get; private set; } = string.Empty;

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
        
        var connectionString = ReadConnectionString();
        if (connectionString == null)
        {
            Environment.Exit(0); // Programmet kan ikke bruges uden en database
            return;
        }
        ConnectionString = connectionString;
        
        _attendanceRepository = new DatabaseAttendanceRepository(ConnectionString);
        _studentRepository = new DatabaseStudentRepository(ConnectionString);
        _absenceService = new AbsenceService(_studentRepository, _attendanceRepository);
    }

    // Switches current view
    // Should switch to StudentListView, but this is placeholder for now.
    public void NavigateStudent(object parameter)
    {
        // Sending a placeholder student since we should get this information from StudentListView
        App.NavigationService.NavigateTo(
            new StudentListViewModel(_absenceService, _studentRepository));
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
    
    // Læser forbindelsesstrengen "AbsenceDB" fra appsettings.json i den mappe, programmet kører fra.
    // Viser en fejlbesked og returnerer null, hvis filen eller forbindelsesstrengen mangler
    private static string? ReadConnectionString()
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
    }
}