using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Data;
using GreenProductivity.Models;
using GreenProductivity.Services; // <-- Добавлено для работы логгера

namespace GreenProductivity.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<TaskItem> Tasks { get; set; }
        public ICollectionView FilteredTasks { get; set; }

        private string _filePath = "tasks.json";

        // По умолчанию фильтр "Все"
        private string _selectedFilter = "Все";

        public string SelectedFilter
        {
            get => _selectedFilter;
            set
            {
                _selectedFilter = value;
                FilteredTasks.Refresh();
                OnPropertyChanged(nameof(SelectedFilter));
            }
        }

        public double ProgressValue
        {
            get
            {
                if (Tasks == null || Tasks.Count == 0) return 0;
                int completed = Tasks.Count(t => t.IsCompleted);
                return ((double)completed / Tasks.Count) * 100;
            }
        }

        public MainViewModel()
        {
            Tasks = new ObservableCollection<TaskItem>();
            Tasks.CollectionChanged += (s, e) => UpdateProgress();

            FilteredTasks = CollectionViewSource.GetDefaultView(Tasks);
            FilteredTasks.Filter = FilterTask;

            LoadTasks();
        }

        private bool FilterTask(object item)
        {
            if (item is TaskItem task)
            {
                // Если выбрано "Все" или пусто - показываем всё
                if (string.IsNullOrEmpty(SelectedFilter) || SelectedFilter == "Все")
                    return true;
                // Иначе сравниваем категорию
                return task.Category == SelectedFilter;
            }
            return false;
        }

        public void AddTask(string title, DateTime date, string category)
        {
            if (string.IsNullOrWhiteSpace(title)) return;

            var newTask = new TaskItem
            {
                Title = title.Trim(),
                TaskDate = date,
                Category = category
            };

            newTask.PropertyChanged += Task_PropertyChanged;
            Tasks.Add(newTask);
            SaveTasks();
        }

        public void RemoveTask(TaskItem task)
        {
            if (Tasks.Contains(task))
            {
                task.PropertyChanged -= Task_PropertyChanged;
                Tasks.Remove(task);
                SaveTasks();
            }
        }

        private void Task_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(TaskItem.IsCompleted))
            {
                UpdateProgress();
            }
        }

        private void UpdateProgress()
        {
            OnPropertyChanged(nameof(ProgressValue));
        }

        public void SaveTasks()
        {
            try
            {
                string jsonString = JsonSerializer.Serialize(Tasks, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, jsonString);
            }
            catch (Exception ex)
            {
                // Заменено на Logger
                Logger.Log("Ошибка сохранения: " + ex.Message);
            }
        }

        private void LoadTasks()
        {
            if (File.Exists(_filePath))
            {
                try
                {
                    string jsonString = File.ReadAllText(_filePath);
                    var loadedTasks = JsonSerializer.Deserialize<ObservableCollection<TaskItem>>(jsonString);
                    if (loadedTasks != null)
                    {
                        Tasks = loadedTasks;
                        foreach (var task in Tasks)
                        {
                            task.PropertyChanged += Task_PropertyChanged;
                        }
                        FilteredTasks = CollectionViewSource.GetDefaultView(Tasks);
                        FilteredTasks.Filter = FilterTask;
                    }
                }
                catch (Exception ex)
                {
                    // Заменено на Logger
                    Logger.Log("Ошибка загрузки: " + ex.Message);
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}