using cafe_demo.Services;

namespace cafe_demo.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly DatabaseService _dbService;
    public string Greeting { get; } = "Welcome to Avalonia!";

    public MainWindowViewModel()
    {
        _dbService = new DatabaseService("Host=localhost;Port=5432;Database=cafe-demo;Username=postgres;Password=70esadel");
    }

}
