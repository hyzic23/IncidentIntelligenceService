using System.ComponentModel.DataAnnotations;

namespace IncidentCopilotService.Api.Dtos;

public record IngestRunbookRequestDto(
    [Required, MaxLength(200)] string Title,
    [Required, MaxLength(20)] string Content
    );