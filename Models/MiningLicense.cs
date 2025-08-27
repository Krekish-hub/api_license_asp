using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using web_api_license.Models;

public class MiningLicense
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "ID")]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        [Display(Name = "Номер лицензии")]
        public string LicenseNumber { get; set; } = string.Empty;
        
        [MaxLength(100)]
        [Display(Name = "Наименование участка недр")]
        public string? AreaName { get; set; }
        
        [MaxLength(150)]
        [Display(Name = "Название")]
        public string? Name { get; set; }
        
        [Display(Name = "Тип полезного ископаемого")]
        public MineralType MineralType { get; set; }
        
        [Display(Name = "Статус")]
        public LicenseStatus Status { get; set; }
        
        [MaxLength(150)]
        [Display(Name = "Владелец")]
        public string? Owner { get; set; }
        
        [MaxLength(100)]
        [Display(Name = "Регион")]
        public string? Region { get; set; }
        
        [MaxLength(200)]
        [Display(Name = "Местоположение")]
        public string? Location { get; set; }
        
        [Display(Name = "Дата выдачи")]
        public DateTime? IssueDate { get; set; }
        
        [Display(Name = "Срок действия до")]
        public DateTime? ExpiryDate { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Стоимость")]
        public decimal? Cost { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Цена")]
        public decimal? Price { get; set; }
        
        [MaxLength(4000)]
        [Display(Name = "Комментарии")]
        public string? Comments { get; set; }
        
        [Display(Name = "Позиция сверху")]
        public double? PositionTop { get; set; }
        
        [Display(Name = "Позиция слева")]
        public double? PositionLeft { get; set; }
        
        [Display(Name = "Широта")]
        public double? Latitude { get; set; }
        
        [Display(Name = "Долгота")]
        public double? Longitude { get; set; }
        
        [Display(Name = "Вид пользования")]
        public UsageType UsageType { get; set; }
        
        [Column(TypeName = "decimal(18,3)")]
        [Display(Name = "Площадь (кв. км)")]
        public decimal? Area { get; set; }
        
        [Display(Name = "Последнее обновление")]
        public DateTime LastUpdated { get; set; }
        
        [MaxLength(20)]
        [Display(Name = "Телефон")]
        public string? ContactPhone { get; set; }
        
        [MaxLength(100)]
        [EmailAddress]
        [Display(Name = "Email")]
        public string? ContactEmail { get; set; }
        
        [MaxLength(150)]
        [Display(Name = "Контактное лицо")]
        public string? ContactRepresentative { get; set; }
        
        [Display(Name = "Дата создания")]
        public DateTime CreatedAt { get; set; }
    
    public MiningLicense()
    {
        CreatedAt = DateTime.UtcNow;
        LastUpdated = DateTime.UtcNow;
        Status = LicenseStatus.Pending;
        MineralType = MineralType.Other;
        UsageType = UsageType.Mining;
    }
}