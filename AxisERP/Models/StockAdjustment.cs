namespace AxisERP.Models
{
    public class StockAdjustment
    {
        public int StockAdjustmentId { get; set; }
        public DateTime AdjustmentDate { get; set; }
        public string Reason { get; set; }
        public int UserId { get; set; }

        public User User { get; set; }
        public ICollection<StockAdjustmentItem> StockAdjustmentItems { get; set; }
    }
}
