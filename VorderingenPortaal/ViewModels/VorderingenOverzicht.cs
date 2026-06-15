using VorderingenPortaal.Entities;

namespace VorderingenPortaal.ViewModels;


// SELECT vt.Naam, v.Bedrag, v.Status, o.Naam, v.Status 
// FROM Vordering v 
// JOIN VorderingType vt ON v.VorderingTypeId = vt.VorderingTypeId
// JOIN Organisatie o ON vt.OrganisatieId = o.OrganisatieId
// WHERE v.BurgerId = @BurgerId
// ORDER BY o.Naam, v.Status

public class VorderingenOverzicht
{
    public string VorderingNaam { get; set; }
    public decimal Bedrag { get; set; }
    public VorderingStatus Status { get; set; }
    public string OrganisatieNaam { get; set; }
}