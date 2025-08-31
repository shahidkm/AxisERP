namespace AxisERP.Models
{

    public class PaymentGateway
    {
        public int PaymentGatewayId { get; set; }
        public string Name { get; set; }
        public string Provider { get; set; }
        public string ApiKey { get; set; }
        public string ApiSecret { get; set; }
        public bool IsActive { get; set; }
    }

}
