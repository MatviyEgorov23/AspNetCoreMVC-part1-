using System.ComponentModel.DataAnnotations;

namespace WebApplication_part1_.Models
{
    public class Contact
    {
        public int Id { get; set; }

        [Display(Name = "Ім'я контакту")]
        public string Name { get; set; }

        [Display(Name = "Мобільний телефон")]
        [Phone]
        public string MobilePhone { get; set; }

        [Display(Name = "Альтернативний телефон")]
        [Phone]
        public string AlternativeMobilePhone { get; set; }

        [Display(Name = "Електронна пошта")]
        [EmailAddress]
        public string Email { get; set; }

        [Display(Name = "Короткий опис")]
        public string Description { get; set; }
    }
}
