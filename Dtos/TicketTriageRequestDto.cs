using System.ComponentModel.DataAnnotations;

namespace IncidentCopilotService.Api.Dtos;

public record TicketTriageRequestDto ([Required, MinLength(10), MaxLength(4000)] string RawText);