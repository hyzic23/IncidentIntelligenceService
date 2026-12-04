namespace IncidentCopilotService.Api.Dtos;

public record TriageServiceResponse(
    TicketTriageResultDto ResultDto,
    long? TokensUsed
    );