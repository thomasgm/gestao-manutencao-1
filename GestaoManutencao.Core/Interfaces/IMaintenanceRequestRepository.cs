/*
Esta interface define o que o banco de dados deve ser capaz de fazer (CRUD), sem se importar com qual banco estamos usando (SQL Server, Oracle, Memória, etc.):
*/
using GestaoManutencao.Core.Entities;
namespace GestaoManutencao.Core.Interfaces
{
    public interface IMaintenanceRequestRepository
    {
        Task<IEnumerable<MaintenanceRequest>> GetAllAsync(); // Listar todas
        Task<MaintenanceRequest?> GetByIdAsync(int id); // Buscar uma específica
        Task<MaintenanceRequest> AddAsync(MaintenanceRequest request); // Cadastrar nova
        Task UpdateAsync(MaintenanceRequest request); // Atualizar dados
        Task DeleteAsync(int id); // Excluir
    }
}