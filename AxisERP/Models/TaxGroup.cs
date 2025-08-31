namespace AxisERP.Models
{

    public class TaxGroup
    {
       
            public int TaxGroupId { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public decimal Rate { get; set; }
            public bool IsActive { get; set; }


            public ICollection<TaxGroupItem> TaxGroupItems { get; set; }
        }
    }

