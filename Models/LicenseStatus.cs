using System.ComponentModel.DataAnnotations;

namespace web_api_license.Models;

public enum LicenseStatus
{
    [Display(Name = "Активна")]
    Active,
    [Display(Name = "Истекла")]
    Expired,
    [Display(Name = "На рассмотрении")]
    Pending,
    [Display(Name = "Аннулирована")]
    Revoked,
    [Display(Name = "Приостановлена")]
    Suspended
}