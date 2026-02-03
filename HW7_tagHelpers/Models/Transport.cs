using System.ComponentModel.DataAnnotations;

namespace HW7_tagHelpers.Models
{
    public class Transport
    {
        [Required(ErrorMessage = "Название обязательно")]
        [Display(Name = "Название транспорта")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Цена обязательна")]
        [Range(1000, 100_000_000, ErrorMessage = "Цена должна быть от 1000 до 100 миллиона рублей")]
        [Display(Name = "Цена (руб)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Описание обязательно")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Описание должно содержать от 10 до 500 символов")]
        [Display(Name = "Описание")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Есть в наличии")]
        public bool IsAvailable { get; set; }

        [Required(ErrorMessage = "Выберите тип транспорта")]
        [Range(1, 3, ErrorMessage = "Недопустимый тип транспорта")]
        public int TypeId { get; set; } // 1 = Авто, 2 = Мото, 3 = Вело

        [Range(0, 5000, ErrorMessage = "Объём двигателя от 0 до 5000 см³")]
        [Display(Name = "Объём двигателя (см³)")]
        public int EngineCapacity { get; set; }

        [Required(ErrorMessage = "Выберите бренд")]
        public int BrandId { get; set; }
    }

   

}
