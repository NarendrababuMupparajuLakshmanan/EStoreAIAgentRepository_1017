namespace ProductAPI.Core.DTOs
{
    public record ProductDTO(
        Guid Id,
        string ProductName,
        string ProductDescription,
        string BrandName,
        string CategoryName,
        string ImageName,
        string ImageUrl,
        decimal Price,
        int Quantity
    );
}
