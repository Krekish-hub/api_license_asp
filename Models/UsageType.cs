using System.ComponentModel.DataAnnotations;

namespace web_api_license.Models;

public enum UsageType
{
    [Display(Name = "Добыча")]
    Mining,
    [Display(Name = "Разведка")]
    Exploration,
    [Display(Name = "Переработка")]
    Processing,
    [Display(Name = "Хранение")]
    Storage,
    [Display(Name = "Транспортировка")]
    Transportation,
    [Display(Name = "Геологическое изучение")]
    GeologicalStudy
}