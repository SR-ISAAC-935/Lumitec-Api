using LumitecAPI.Clases;
using LumitecAPI.Models.DTOS;

namespace LumitecAPI.Services.DeudoresServices.Interfaz
{
    public interface IDeudoresService
    {
        Task<ClsServiceResult<List<DeudaDTO>>> GetDeudas(int id);
        Task<ClsServiceResult<ListaNegraDTO>> CreateDeuda(ListaNegraDTO deuda);
        Task<ClsServiceResult<ListaNegraDTO>> UpdateDeuda(List<ListaNegraDTO> deuda, int id);
        Task<ClsServiceResult<bool>> DeleteDeuda(int id);

    }
}
