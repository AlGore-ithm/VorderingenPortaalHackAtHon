using System.ComponentModel.DataAnnotations;

namespace VorderingenPortaal.Entities;

public class Burger
{
    public int BurgerId { get; set; }
    public decimal Bsn { get; set; }

    [Required, MinLength(2), MaxLength(100)]
    public string Naam { get; set; }
}