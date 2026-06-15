namespace VorderingenPortaal.Entities;

public class Betaling
{
    public int BedragId { get; set; } 
    public int VorderingId { get; set; } 
    public decimal Bedrag { get; set; } 
    public DateTime Datum { get; set; } 
}