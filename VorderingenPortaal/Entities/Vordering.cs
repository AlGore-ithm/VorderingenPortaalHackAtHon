using System.ComponentModel.DataAnnotations;

namespace VorderingenPortaal.Entities;

public class Vordering
{
    public int VorderingId { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "Selecteer een burger")]
    public int BurgerId { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "Selecteer een vorderingtype")]
    public int VorderingTypeId { get; set; }
    
    [Required, Range(0, 10000, ErrorMessage = "Bedrag moet tussen 0 en 10000 zijn")]
    public decimal Bedrag { get; set; }
    
    [Required, DataType(DataType.Date)]
    public DateTime BetaalTermijn { get; set; }
    
    public required VorderingStatus Status { get; set; }
}

public enum VorderingStatus
{
    Open,
    Betaald,
    Termijn1Verstreken,
    Termijn2Verstreken,
    IncassoProcedure
}

