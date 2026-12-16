using ProductAPI.Core.DTOs;
using ProductAPI.Core.Models;

namespace ProductAPI.Application.Mappers
{
    public static class ProductMapper
    {

        public static List<ProductDTO>
            ToMapProductModels(this List<ProductModel> productModels)
        {

            List<ProductDTO> productDTOs = null;

            if (productModels != null && productModels.Count != 0)
            {
                productDTOs = new List<ProductDTO>();
                foreach (ProductModel productModel in productModels)
                {
                    productDTOs.Add(productModel.ToMapProductModel());
                }
            }

            return productDTOs;
        }

        public static ProductDTO
            ToMapProductModel(this ProductModel productModel)
        {
            ProductDTO productDTO = null;
            if (productModel != null)
            {
                productDTO = new ProductDTO(
                    productModel.Id,
                    productModel.ProductName,
                    productModel.ProductDescription,
                    productModel.BrandName,
                    productModel.CategoryName,
                    productModel.ImageName,
                    productModel.ImageUrl,
                    productModel.Price,
                    productModel.Quantity
                );
            }
            return productDTO;
        }
    }
}
