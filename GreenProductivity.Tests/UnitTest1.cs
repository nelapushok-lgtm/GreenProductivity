using Xunit;
using GreenProductivity.ViewModels;
using GreenProductivity.Models;
using System;
using System.Linq;

namespace GreenProductivity.Tests
{
    public class TaskTests
    {
        [Fact]
        public void AddTask_ShouldIncreaseTaskCount_AndSetProperties()
        {
            // Arrange (Подготовка)
            var viewModel = new MainViewModel();
            int initialCount = viewModel.Tasks.Count;
            string title = "Купить молоко";
            DateTime date = new DateTime(2026, 12, 1);
            string category = "Семья";

            // Act (Действие)
            viewModel.AddTask(title, date, category);

            // Assert (Проверка)
            Assert.Equal(initialCount + 1, viewModel.Tasks.Count);

            var addedTask = viewModel.Tasks.Last();
            Assert.Equal(title, addedTask.Title);
            Assert.Equal(date, addedTask.TaskDate);
            Assert.Equal(category, addedTask.Category);
            Assert.False(addedTask.IsCompleted); // По умолчанию задача не выполнена
        }

        [Fact]
        public void RemoveTask_ShouldDecreaseTaskCount()
        {
            // Arrange
            var viewModel = new MainViewModel();
            viewModel.AddTask("Тестовая задача", DateTime.Now, "Работа");
            var taskToRemove = viewModel.Tasks.Last();
            int initialCount = viewModel.Tasks.Count;

            // Act
            viewModel.RemoveTask(taskToRemove);

            // Assert
            Assert.Equal(initialCount - 1, viewModel.Tasks.Count);
            Assert.DoesNotContain(taskToRemove, viewModel.Tasks);
        }

        [Fact]
        public void ProgressValue_ShouldCalculateCorrectPercentage()
        {
            // Arrange
            var viewModel = new MainViewModel();
            // Очищаем список от старых задач (если они загрузились из файла)
            viewModel.Tasks.Clear();

            viewModel.AddTask("Задача 1", DateTime.Now, "Работа");
            viewModel.AddTask("Задача 2", DateTime.Now, "Работа");
            viewModel.AddTask("Задача 3", DateTime.Now, "Работа");
            viewModel.AddTask("Задача 4", DateTime.Now, "Работа");

            // Act
            // Отмечаем 2 задачи из 4 как выполненные (должно быть 50%)
            viewModel.Tasks[0].IsCompleted = true;
            viewModel.Tasks[1].IsCompleted = true;

            // Assert
            Assert.Equal(50, viewModel.ProgressValue);

            // Отмечаем еще одну (3 из 4 = 75%)
            viewModel.Tasks[2].IsCompleted = true;
            Assert.Equal(75, viewModel.ProgressValue);
        }
    }
}