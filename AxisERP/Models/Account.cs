namespace AxisERP.Models
{
    public class Account
    {
        public int AccountId { get; set; }
        public string Name { get; set; }
        public string Type { get; set; } // e.g., Asset, Liability, Equity, Revenue, Expense
        public string Code { get; set; }
        public bool IsActive { get; set; }
        public string Description { get; set; }
    }
}
