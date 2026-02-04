using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplication_part1_.Models
{
    public class Note
    {
        public int Id { get; set; }

        [Display(Name = "Назва замітки")]
        public string Title { get; set; }

        [Display(Name = "Текст замітки")]
        public string Text { get; set; }

        [Display(Name = "Дата створення")]
        [DataType(DataType.Date)]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "Теги")]
        public List<string> Tags { get; set; } = new List<string>();

        public Note()
        {
            CreatedDate = DateTime.Now;
        }
    }
}
