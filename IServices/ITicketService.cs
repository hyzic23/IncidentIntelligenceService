using IncidentCopilotService.Api.Dtos;

namespace IncidentCopilotService.Api.IServices;

public interface ITicketService
{
    Task<TriageServiceResponse?> TriageAsync(
        string rawText, CancellationToken cancellationToken = default);

    Task<ResolveTicketResponseDto> ResolveAsync(
        string rawText, CancellationToken cancellationToken = default);
}