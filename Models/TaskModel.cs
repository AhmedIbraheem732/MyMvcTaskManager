namespace MyMvcTaskManager.Models
{
    public class TaskModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }

        public DateTime DueDate { get; set; }
    }
}