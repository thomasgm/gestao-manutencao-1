using GestaoManutencao.Core.Entities;
using GestaoManutencao.Core.Interfaces;

namespace GestaoManutencao.Core.Services;

public class MaintenanceRequestService : IMaintenanceRequestService
{
    private readonly IMaintenanceRequestRepository _repository;

    // Construtor: Solicita ao .NET a injeção do repositório configurado
    public MaintenanceRequestService(IMaintenanceRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<MaintenanceRequest>> GetAllRequestsAsync() => 
        await _repository.GetAllAsync();

    public async Task<MaintenanceRequest?> GetRequestByIdAsync(int id) => 
        await _repository.GetByIdAsync(id);

    public async Task<MaintenanceRequest> CreateRequestAsync(MaintenanceRequest request)
    {
        // Regra de Ouro: Seta automaticamente os metadados de criação e status inicial
        request.RequestDate = DateTime.Today;
        request.RequestTime = DateTime.Now.TimeOfDay;
        request.Status = "Em Aberto";
        
        return await _repository.AddAsync(request);
    }

    public async Task UpdateRequestAsync(MaintenanceRequest request)
    {
        var existingRequest = await _repository.GetByIdAsync(request.Id);
        if (existingRequest == null)
        {
            throw new ArgumentException("Solicitação não encontrada");
        }

        // Regra: Atualiza somente os campos editáveis permitidos, protegendo os campos de auditoria
        existingRequest.Sector = request.Sector;
        existingRequest.Type = request.Type;
        existingRequest.Nature = request.Nature;
        existingRequest.Description = request.Description;
        existingRequest.Priority = request.Priority;
        existingRequest.ScheduledDate = request.ScheduledDate;
        existingRequest.CompletionDate = request.CompletionDate;
        existingRequest.ServicePerformed = request.ServicePerformed;
        existingRequest.PerformerName = request.PerformerName;
        existingRequest.Status = request.Status;

        await _repository.UpdateAsync(existingRequest);
    }

    public async Task DeleteRequestAsync(int id) => 
        await _repository.DeleteAsync(id);
}
