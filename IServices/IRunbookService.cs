using IncidentCopilotService.Api.Dtos;

namespace IncidentCopilotService.Api.IServices;

public interface IRunbookService
{
    Task<IngestServiceResponseDto> IngestAsync(
        string title, string content, CancellationToken cancellationToken =  default);
}