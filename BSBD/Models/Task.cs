namespace BSBD.Models
{
    internal class Task
    {
        public int Id { get; set; }
        public int GoalId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Deadline { get; set; } = string.Empty;
        public string Completeness { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
    }
}
