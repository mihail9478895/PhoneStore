using System.ComponentModel.DataAnnotations;

namespace PhoneStoreApp.Models
{
    public class Phone
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Моделът е задължителен")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Името трябва да е между 2 и 50 символа")]
        [Display(Name = "Модел")]
        public string ModelName { get; set; } = "";

        [Required(ErrorMessage = "Марката е задължителна")]
        [Display(Name = "Марка")]
        public string Brand { get; set; } = "";

        [Required(ErrorMessage = "Цената е задължителна")]
        [Range(0.01, 10000, ErrorMessage = "Цената трябва да е между 0.01 и 10 000 лв.")]
        [Display(Name = "Цена")]
        public decimal Price { get; set; }

        [Display(Name = "Описание")]
        public string Description { get; set; } = "";

        [Display(Name = "Линк към снимка")]
        [Url(ErrorMessage = "Моля, въведете валиден интернет адрес")]
        public string ImageUrl { get; set; } = "";
    }
}