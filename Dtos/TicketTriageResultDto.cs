using IncidentCopilotService.Api.Enums;

namespace IncidentCopilotService.Api.Dtos;

public record TicketTriageResultDto(
    TicketSeverity Severity,
    string AffectedService,
    string Summary,
    List<string> Tags,
    double ConfidenceScore
    );