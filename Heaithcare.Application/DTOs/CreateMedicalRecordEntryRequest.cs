using System.ComponentModel.DataAnnotations;

namespace Healthcare.Application.DTOs;

public class CreateMedicalRecordEntryRequest
{
    [Required]
    [MaxLength(50)]
    public string EntryType { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(4000)]
    public string Description { get; set; } = string.Empty;
}