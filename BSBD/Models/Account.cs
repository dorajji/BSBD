namespace BSBD.Models
{
    internal class Account
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public string Note { get; set; } = string.Empty;
    }
}
