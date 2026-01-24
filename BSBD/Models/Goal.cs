namespace BSBD.Models
{
    internal class Goal
    {
        public int Id { get; set; } 
        public string Name { get; set; } = string.Empty;
        public string Deadline { get; set; } = string.Empty;
        public string Completeness { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
    }
}
