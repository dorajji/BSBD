namespace BSBD.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan? Time { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
    }
}
