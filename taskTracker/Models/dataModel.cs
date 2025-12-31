namespace taskTracker.Models
{
    public class dataModel
    {
        public int Id { get; set; }
        public required string TaskName { get; set; }
        public required string TaskDescription { get; set; }
        public taskStatusEnum Status { get; set; }
        public DateTime createdAt { get; set; } = DateTime.Now;
        public DateTime updatedAt { get; set; } = DateTime.Now;
    }

    public enum taskStatusEnum
    {
        Pending = 0,
        Notstarted = 1,
        InProgress = 2,
        Done = 3
    }
}
