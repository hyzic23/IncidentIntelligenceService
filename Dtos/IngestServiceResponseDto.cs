namespace IncidentCopilotService.Api.Dtos;

public record IngestServiceResponseDto(
    int IngestedChunks,
    string Title
    );