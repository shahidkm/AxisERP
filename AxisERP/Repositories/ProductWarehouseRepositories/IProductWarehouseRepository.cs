using AxisERP.Models;

namespace AxisERP.Repositories.ProductWarehouseRepositories
{
    public interface IProductWarehouseRepository
    {
        Task<string> CreateProductWarehouse(ProductWarehouse productWarehouse);
        Task<List<ProductWarehouse>> GetProductWarehouses();
     
    }
}
