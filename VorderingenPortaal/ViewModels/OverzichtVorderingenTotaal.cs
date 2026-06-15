using VorderingenPortaal.Entities;

namespace VorderingenPortaal.ViewModels;

public class OverzichtVorderingenTotaal
{
    public int VorderingId { get; set; }
    public int BurgerId { get; set; }
    public string BurgerNaam { get; set; } = string.Empty;
    public decimal Bsn { get; set; }
    public string OrganisatieNaam { get; set; } = string.Empty;
    public decimal BedragVordering { get; set; }
    public VorderingStatus Status { get; set; } 
    public decimal TotaalBetaald { get; set; }

    public string VorderingTypeNaam { get; set; } = string.Empty;
    
    public decimal VerhogingPercentage1 { get; set; }
    public decimal VerhogingPercentage2 { get; set; }
    public DateTime BetaalTermijn { get; set; }
}