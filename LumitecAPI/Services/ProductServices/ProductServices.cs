using LumitecAPI.Clases;
using LumitecAPI.Data;
using LumitecAPI.Models;
using LumitecAPI.Models.DTOS;
using LumitecAPI.Services.ProductServices.ProductInterface;
using Microsoft.EntityFrameworkCore;

namespace LumitecAPI.Services.ProductServices
{
    public class ProductServices : IProductService
    {
        private readonly ILogger<ProductServices> _logger;
        private readonly LumitecContext _context;

        public ProductServices(ILogger<ProductServices> logger, LumitecContext context)
        {
            _logger = logger;
            _context = context;
        }
        public async Task<ClsServiceResult<List<ProductDTO>>> CreateProduct(List<ProductDTO> dto)
        {
           
            if ( dto == null|| !dto.Any())
            {
                return ClsServiceResult<List<ProductDTO>>.Fail("no hay lista de productos disponibles");
            }
            if (dto.Any(x => x.Product_Name == null))
            {
                return ClsServiceResult<List<ProductDTO>>.Fail("Verifica el nombre de los productos");
            }
            if (dto.Any(x => x.Product_Provider == null))
            {
                return ClsServiceResult<List<ProductDTO>>.Fail("Verifica el nombre de los proveedores");
            }
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var productsCreation= dto.Select(x => new Product
                {
                    Product_Name = x.Product_Name,
                    Product_Provider = x.Product_Provider,
                    Product_Prices = x.Product_Prices,
                    Product_buyed = x.Product_buyed,
                    Product_Stock = x.Product_Stock
                });
                await _context.Products.AddRangeAsync(productsCreation);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return ClsServiceResult<List<ProductDTO>>.Ok("productos creados con exito",dto);
            }
            catch (Exception e)
            {
                await transaction.RollbackAsync();
                _logger.LogError(e, "Error al crear los productos");
                return ClsServiceResult<List<ProductDTO>>.Fail("Error al crear los productos");
            }
            
        }
        public async Task<ClsServiceResult<List<ProductDTO>>> GetProduct()
        {
            try {
                var products = await _context.Products.Select(x => new ProductDTO
                {
                    ID_Product = x.ID_Product,
                    Product_Name = x.Product_Name,
                    Product_Provider = x.Product_Provider,
                    Product_Prices = x.Product_Prices,
                    Product_Stock = x.Product_Stock,
                    Product_buyed = x.Product_buyed
                }).ToListAsync();
                if(products == null || !products.Any())
                {
                    return ClsServiceResult<List<ProductDTO>>.Fail("No hay productos disponibles");
                }
                return ClsServiceResult<List<ProductDTO>>.Ok("Productos obtenidos con exito", products);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error al obtener los productos");
                return ClsServiceResult<List<ProductDTO>>.Fail("Error al obtener los productos");
            }
        }
        public async  Task<ClsServiceResult<bool>> DeleteProduct(int id)
        {
            if (id <= 0)
            {
                return ClsServiceResult<bool>.Fail("ID de producto no valido");
            }
            try
            {
                var result= await _context.Products.FirstOrDefaultAsync(x=>id.Equals(x.ID_Product));
                if (result == null)
                {
                    return ClsServiceResult<bool>.Fail("Producto no encontrado");
                }
                 _context.Products.Remove(result);
                await _context.SaveChangesAsync();
                return ClsServiceResult<bool>.Ok("Producto eliminado con exito", true);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error al eliminar el producto");
                return ClsServiceResult<bool>.Fail("Error al eliminar el producto");
            }
        }
        public async Task<ClsServiceResult<ProductDTO>> UpdateProduct(int id, ProductDTO dto)
        {
            if (id <= 0)
            {
                return ClsServiceResult<ProductDTO>.Fail("Numero de producto inexistente");
            }
            if (dto == null)
            {
                return ClsServiceResult<ProductDTO>.Fail("No hay datos para actualizar el producto");
            }
            try 
            {
                var modified= await _context.Products.FirstOrDefaultAsync(x => id.Equals(x.ID_Product));
                if (modified == null)
                {
                    return ClsServiceResult<ProductDTO>.Fail("Ningun product disponible");
                }
                modified.Product_Name = dto.Product_Name ?? modified.Product_Name;
                modified.Product_Provider = dto.Product_Provider ?? modified.Product_Provider;
                modified.Product_Stock = dto.Product_Stock != 0 ? dto.Product_Stock : modified.Product_Stock;
                modified.Product_Prices = dto.Product_Prices != 0 ? dto.Product_Prices : modified.Product_Prices;
                await _context.SaveChangesAsync();
              
                return ClsServiceResult<ProductDTO>.Ok("Producto actualizado con exito", new ProductDTO {
                    Product_Name = modified.Product_Name,
                    Product_buyed = modified.Product_buyed,
                    Product_Prices = modified.Product_Prices,
                    Product_Provider= modified.Product_Provider,
                    Product_Stock= modified.Product_Stock
                });
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error al actualizar el producto");
                return ClsServiceResult<ProductDTO>.Fail("Error al actualizar el producto");
            }
        }
    }
}
