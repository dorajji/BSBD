namespace BSBD.Models
{
    internal class Event
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Date { get; set; }
        public string Time { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
    }
}
