using System.Windows;
using GreenProductivity.Views;

namespace GreenProductivity
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // При запуске сразу показываем стартовый экран
            MainContent.Content = new StartView();
        }

        // Этот метод вызовется, когда нажмут кнопку START
        public void ShowMainScreen()
        {
            MainContent.Content = new MainView();
        }
    }
}