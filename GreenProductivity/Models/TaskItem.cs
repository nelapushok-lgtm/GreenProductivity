using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace GreenProductivity.Models
{
    public class TaskItem : INotifyPropertyChanged
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;

        private bool _isCompleted;
        public bool IsCompleted
        {
            get => _isCompleted;
            set
            {
                _isCompleted = value;
                OnPropertyChanged(); // Сообщаем интерфейсу, что галочка изменилась
            }
        }

        public DateTime TaskDate { get; set; } = DateTime.Now;
        public string Category { get; set; } = "Работа";

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}