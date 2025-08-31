namespace AxisERP.DTOs.WarehouseDtos
{
    public class CreateWarehouseDto
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Address { get; set; }
        public string ContactPerson { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public bool IsMainWarehouse { get; set; }
    }
}
