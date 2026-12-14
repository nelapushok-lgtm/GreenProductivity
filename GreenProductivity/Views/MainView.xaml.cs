using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Text.RegularExpressions; // <-- Добавлено для работы Regex
using GreenProductivity.ViewModels;
using GreenProductivity.Models;

namespace GreenProductivity.Views
{
    public partial class MainView : UserControl
    {
        private MainViewModel _viewModel;

        public MainView()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();
            this.DataContext = _viewModel;
        }

        // --- ДОБАВЛЕНИЕ ЗАДАЧИ ---
        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            string title = TaskInput.Text;

            // 1. Проверка, чтобы не добавлялась пустая задача или плейсхолдер
            if (string.IsNullOrWhiteSpace(title) || title == TryFindResource("Placeholder")?.ToString())
                return;

            // 2. Проверка через Regex: строка должна содержать хотя бы одну букву (русскую/английскую) или цифру
            if (!Regex.IsMatch(title, @"[a-zA-Zа-яА-Я0-9]"))
            {
                MessageBox.Show("Задача должна содержать хотя бы одну букву или цифру!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime date = TaskDatePicker.SelectedDate ?? DateTime.Now;
            string category = (CategoryComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Работа";

            _viewModel.AddTask(title, date, category);

            // Возвращаем плейсхолдер после добавления
            TaskInput.Text = TryFindResource("Placeholder")?.ToString();
            TaskInput.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(153, 153, 153));
        }

        // Добавление по Enter
        private void TaskInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                AddTask_Click(sender, e);
            }
        }

        // --- УДАЛЕНИЕ ЗАДАЧИ ---
        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.CommandParameter is TaskItem taskToDelete)
            {
                _viewModel.RemoveTask(taskToDelete);
            }
        }

        // --- ЗАВЕРШЕНИЕ ДНЯ ---
        private void FinishDay_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.SaveTasks();
            MessageBox.Show("Задачи сохранены! Хорошего дня!");
            Application.Current.Shutdown(); // Закрывает программу
        }

        // --- ЭФФЕКТЫ ПОЛЯ ВВОДА (ПЛЕЙСХОЛДЕР) ---

        private void TaskInput_GotFocus(object sender, RoutedEventArgs e)
        {
            if (TaskInput.Text == TryFindResource("Placeholder")?.ToString())
            {
                TaskInput.Text = string.Empty;
                TaskInput.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Black);
            }
        }

        private void TaskInput_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TaskInput.Text))
            {
                TaskInput.Text = TryFindResource("Placeholder")?.ToString();
                TaskInput.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(153, 153, 153));
            }
        }

        // --- СПРАВКА ---
        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            HelpWindow helpWindow = new HelpWindow();
            helpWindow.ShowDialog(); // ShowDialog делает окно модальным
        }
    }
}