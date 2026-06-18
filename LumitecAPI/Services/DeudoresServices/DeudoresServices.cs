using LumitecAPI.Clases;
using LumitecAPI.Data;
using LumitecAPI.Models;
using LumitecAPI.Models.DTOS;
using LumitecAPI.Services.DeudoresServices.Interfaz;
using Microsoft.EntityFrameworkCore;

namespace LumitecAPI.Services.DeudoresServices
{
    public class DeudoresServices : IDeudoresService
    {
        private readonly LumitecContext _context;
        private readonly ILogger<DeudoresServices> _logger;
        public DeudoresServices(LumitecContext context, ILogger<DeudoresServices> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<ClsServiceResult<ListaNegraDTO>> CreateDeuda(ListaNegraDTO deuda)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try {

                if (deuda == null|| deuda.IdConsumidor==0)
                {
                    ClsServiceResult<ListaNegraDTO>.Fail("La lista de deudas no puede estar vacía.");
                }
                var prodsqty = deuda.cart.ToDictionary(x=>x.ID_product,x=>x.Qty);
                var prods= await _context.Products.AsNoTracking().Where(x => prodsqty.Keys.Contains(x.ID_Product)).Select(s=> new { 
                s.ID_Product,
                s.Product_Prices,
                quantity= prodsqty[s.ID_Product]
                }).ToListAsync();
                var TodayDeudor = _context.ListaNegras.Where(x => x.FechaVenta.Date == DateTime.Now && x.IdConsumidor == deuda.IdConsumidor).ToList();
                //if (TodayDeudor != null && TodayDeudor.Any())
                //{
                //   return  ClsServiceResult<ListaNegraDTO>.Ok("deuda actualizada", deuda);   
                //}
                var result =  new ListaNegra
                {
                    FechaVenta = DateTime.Now,
                    Deuda = deuda.Deuda,
                    IdConsumidor = deuda.IdConsumidor,
                    IdComprador = deuda.idComprador,
                    IdEstado = 1,
                };
                _context.ListaNegras.Add(result);
                var insertedDebt = prods.Select(qty=>new DetalleListaNegra { 
                IdListado=result.IdListado,
                IdProducto = qty.ID_Product,
                Cantidad= qty.quantity,
                Precio = qty.Product_Prices,
                    fechaCompra = DateOnly.FromDateTime(DateTime.Now),
                }).ToList();
                if (insertedDebt==null) 
                {
                    return ClsServiceResult<ListaNegraDTO>.Fail("");
                }
                _context.DetalleListaNegras.AddRange(insertedDebt);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return ClsServiceResult<ListaNegraDTO>.Ok("Deuda creada exitosamente", deuda);
            }
            catch (Exception e)
            {
                await transaction.RollbackAsync();
                _logger.LogError(e, "error al crear la deuda");
                return ClsServiceResult<ListaNegraDTO>.Fail("");
            }
            
        }

        public async Task<ClsServiceResult<bool>> DeleteDeuda(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (id <= 0)
                {
                    return ClsServiceResult<bool>.Fail("El ID de la deuda no es válido.");
                }
                var remove = _context.ListaNegras.Include(x=>x.DetalleListaNegras).FirstOrDefault(l=>l.IdListado==id);
                if (remove==null)
                {
                    return ClsServiceResult<bool>.Fail("No hay datos de esa deuda");
                }
                _context.DetalleListaNegras.RemoveRange( remove.DetalleListaNegras);
                _context.ListaNegras.Remove(remove);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return ClsServiceResult<bool>.Ok("Deuda eliminada exitosamente", true);
            }
            catch (Exception E)
            {
                _logger.LogError(E, "error al eliminar la deuda");
                await transaction.RollbackAsync();
                return ClsServiceResult<bool>.Fail("Error al eliminar la deuda");
            }
        }

        public async Task<ClsServiceResult<List<DeudaDTO>>> GetDeudas(int id)
        {
            try {
                var deudores = (from l in _context.ListaNegras
                               join c in _context.Consumidores
                                   on l.IdComprador equals c.IdConsumidor
                               join ele in _context.Consumidores
                                   on l.IdConsumidor equals ele.IdConsumidor
                               where ele.Id_Role == 1 // Electricista
                               where c.Id_Role == 2 // Consumidor
                               where l.IdConsumidor == id
                               select new DeudaDTO
                               {
                                   IdListado = l.IdListado,
                                   electricista = ele.NombreConsumidor,
                                   consumidor = c.NombreConsumidor,
                                   Deuda = l.Deuda,
                                   idEstado = l.IdEstado.ToString(),
                                   FechaVenta = l.FechaVenta
                               }).ToList();
                if(deudores == null || !deudores.Any())
                {
                    return ClsServiceResult<List<DeudaDTO>>.Fail("No se encontraron deudas para el consumidor especificado.");
                }
                return ClsServiceResult<List<DeudaDTO>>.Ok("Deudor encontrado", deudores);
            }
            catch (Exception E)
            {
                _logger.LogError(E.Message, "error al crear la deuda");
                return ClsServiceResult<List<DeudaDTO>>.Fail("");
            }
        }

        public async Task<ClsServiceResult<ListaNegraDTO>> UpdateDeuda(List<ListaNegraDTO> deuda, int id)
        {
            throw new NotImplementedException();
        }
        public async Task<ClsServiceResult<bool>> AbonosDeuda(AbonosDTO dto)
        {
            if (dto==null)
            {
                return ClsServiceResult<bool>.Fail("No hay nada con que buscar");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var inserts = new Abono
                {
                    Factura_Deuda = dto.Factura_Deuda,
                    ID_Usuario = dto.ID_Usuario,
                    Abono_deuda = dto.Abono_deuda,
                    Fecha_Abono = DateTime.Now
                };
                await _context.Abonos.AddAsync(inserts);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return ClsServiceResult<bool>.Ok("Abono creado exitosamente", true);
            }
            catch (Exception E)
            {
                _logger.LogError(E.Message, "error al crear el abono");
                await transaction.RollbackAsync();
                return ClsServiceResult<bool>.Fail("Error al crear el abono");
            }
        }
        
    }
}
