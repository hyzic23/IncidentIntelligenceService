using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pgvector;

namespace IncidentCopilotService.Api.Models;

public class RunbookChunk
{
    public int Id { get; set; }
    
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    public string Content { get; set; } = string.Empty;
    
    // 1536 matches OpenAI's text-embedding-3-small dimensions
    [Column(TypeName = "Vector(1536)")] 
    public Vector Embedding { get; set; } = null;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}