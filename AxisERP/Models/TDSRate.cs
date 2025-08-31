namespace AxisERP.Models
{
    public class TDSRate
    {
        public int TDSRateId { get; set; }
        public string Name { get; set; }
        public decimal Rate { get; set; }
        public string Section { get; set; }
        public bool IsActive { get; set; }
    }

}
