using ArtisanCollective.DataAccess.Model;
using ArtisanCollective.RestAPI.DTO;

namespace ArtisanCollective.RestAPI.ModelConvert
{
    public class ProductDTOConvert
    {
        public static List<ProductDTO?>? GetProductDTOCollection(IEnumerable<Product> products)
        {
            List<ProductDTO?>? productsDTOList = new();

            foreach (Product product in products)
            {
                productsDTOList.Add(ConvertProductToDTO(product));
            }

            return productsDTOList;
        }

        public static ProductDTO? GetProductDTO(Product product)
        {
            ProductDTO? productDTO = null;
            if (product != null)
            {
                productDTO = ConvertProductToDTO(product);
            }
            return productDTO;
        }

        private static ProductDTO ConvertProductToDTO(Product product) 
        {
            ProductDTO productDTO = new();
            productDTO.ProductID = product.ProductID;
            productDTO.ProductName = product.ProductName;
            productDTO.Price = product.Price;
            productDTO.Quantity = product.Quantity;
            return productDTO;
        }
    }
}
