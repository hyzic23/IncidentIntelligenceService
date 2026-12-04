namespace IncidentCopilotService.Api.Dtos;

public record ResolveTicketResponse(
    string ResolutionPlan,
    List<string> CitedRunbooks,
    bool ManualReviewRequired
    );