using System.Collections.ObjectModel;
using System.Text.Json;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }
        public class TaskItem { public string Title { get; set; } public bool IsCompleted { get; set; } }
        public ObservableCollection<TaskItem> Tasks { get; set; } = new();
        private async void OnAddTaskClicked(object sender, EventArgs e)
        {
            Tasks.Add(new TaskItem { Title = TaskEntry.Text });
            await SaveTasksAsync();
        }
        private async Task SaveTasksAsync()
        {
            string json = JsonSerializer.Serialize(Tasks);
            await File.WriteAllTextAsync("tasks.json", json);
        }
    }
}
