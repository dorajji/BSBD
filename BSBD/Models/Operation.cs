namespace BSBD.Models
{
    public class Operation
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public string Type { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public string Note { get; set; } = string.Empty;
    }
}
