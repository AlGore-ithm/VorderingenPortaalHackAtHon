using System.ComponentModel.DataAnnotations;

namespace VorderingenPortaal.Entities;

public class Organisatie
{
    public int OrganisatieId { get; set; }
    
    [Required, MinLength(2), MaxLength(100)]
    public string Naam { get; set; }
}