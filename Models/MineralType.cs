using System.ComponentModel.DataAnnotations;

namespace web_api_license.Models;

public enum MineralType
{
    [Display(Name = "Золото")]
    Gold,
    [Display(Name = "Серебро")]
    Silver,
    [Display(Name = "Медь")]
    Copper,
    [Display(Name = "Уголь")]
    Coal,
    [Display(Name = "Железо")]
    Iron,
    [Display(Name = "Алмазы")]
    Diamond,
    [Display(Name = "Уран")]
    Uranium,
    [Display(Name = "Литий")]
    Lithium,
    [Display(Name = "Другое")]
    Other
}
