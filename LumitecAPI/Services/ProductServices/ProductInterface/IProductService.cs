using LumitecAPI.Clases;
using LumitecAPI.Models;
using LumitecAPI.Models.DTOS;

namespace LumitecAPI.Services.ProductServices.ProductInterface
{
    public interface IProductService
    {
        Task<ClsServiceResult<List<ProductDTO>>> CreateProduct(List<ProductDTO>dto);
        Task<ClsServiceResult<List<ProductDTO>>> GetProduct();
        Task<ClsServiceResult<ProductDTO>> UpdateProduct(int id, ProductDTO dto);
        Task<ClsServiceResult<bool>> DeleteProduct(int id);

    }
}
