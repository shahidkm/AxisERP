namespace AxisERP.Models
{
    public class ProjectExpense
    {
        public int ProjectExpenseId { get; set; }
        public int ProjectId { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }

        public Project Project { get; set; }
    }
}
