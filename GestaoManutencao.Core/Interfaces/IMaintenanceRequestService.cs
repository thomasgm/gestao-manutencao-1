/*
Define quais são as regras de operação que o nosso front-end ou outras partes do sistema podem acionar:
*/
using GestaoManutencao.Core.Entities;
namespace GestaoManutencao.Core.Interfaces;
public interface IMaintenanceRequestService
{
    Task<IEnumerable<MaintenanceRequest>> GetAllRequestsAsync();
    Task<MaintenanceRequest?> GetRequestByIdAsync(int id);
    Task<MaintenanceRequest> CreateRequestAsync(MaintenanceRequest request);
    Task UpdateRequestAsync(MaintenanceRequest request);
    Task DeleteRequestAsync(int id);
}