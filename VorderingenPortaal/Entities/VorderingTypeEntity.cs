using System.ComponentModel.DataAnnotations;

namespace VorderingenPortaal.Entities;

public class VorderingTypeEntity
{
    public int VorderingTypeId { get; set; } 
    public int OrganisatieId { get; set; }
    
    [Required, MaxLength(100)]
    public required string Naam { get; set; }
    
    [Range(0, 100, ErrorMessage = "Verhogingpercentage moet tussen 0 en 100% zijn")]
    public decimal VerhogingPercentage1 { get; set; }
    
    [Range(0, 100, ErrorMessage = "Verhogingpercentage moet tussen 0 en 100% zijn")]
    public decimal VerhogingPercentage2 { get; set; }
}