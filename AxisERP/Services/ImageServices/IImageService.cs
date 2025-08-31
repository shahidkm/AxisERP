namespace AxisERP.Services.ImageServices
{
    public interface IImageService
    {
        Task<string> SaveImageAsync(IFormFile file);
    }
}
