using System.Windows;
using System.Windows.Controls;

namespace GreenProductivity.Views
{
    public partial class StartView : UserControl
    {
        public StartView()
        {
            InitializeComponent();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            // Находим главное окно приложения и просим его показать главный экран
            if (Window.GetWindow(this) is MainWindow mainWindow)
            {
                mainWindow.ShowMainScreen();
            }
      
        }
        private void LanguageComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LanguageComboBox.SelectedIndex == 0) // Русский
            {
                var dict = new ResourceDictionary { Source = new Uri("Resources/Lang.ru.xaml", UriKind.Relative) };
                Application.Current.Resources.MergedDictionaries.Clear();
                Application.Current.Resources.MergedDictionaries.Add(dict);
            }
            else if (LanguageComboBox.SelectedIndex == 1) // Английский
            {
                var dict = new ResourceDictionary { Source = new Uri("Resources/Lang.en.xaml", UriKind.Relative) };
                Application.Current.Resources.MergedDictionaries.Clear();
                Application.Current.Resources.MergedDictionaries.Add(dict);
            }
        }
    }

}