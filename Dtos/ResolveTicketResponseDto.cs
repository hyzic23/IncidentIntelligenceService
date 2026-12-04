namespace IncidentCopilotService.Api.Dtos;

public record ResolveTicketResponseDto(
    string ResolutionPlan,
    List<string> CitedRunbooks,
    bool ManualReviewRequired
    );