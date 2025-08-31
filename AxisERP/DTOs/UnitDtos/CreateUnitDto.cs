namespace AxisERP.DTOs.UnitDtos
{
    public class CreateUnitDto
    {
        public string Name { get; set; }
        public string? Symbol { get; set; } 
        public string Description { get; set; }
        public string EntryBy { get; set; }
        public bool IsActive { get; set; }
    }
}
