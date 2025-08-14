namespace To_Do_Api.Domain.Entities;

public class TodoItem
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public bool isCompleted { get; set; } = false;
    public DateTime CreatedAt { get; set; }
}