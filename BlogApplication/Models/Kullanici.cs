using System.ComponentModel.DataAnnotations;
using Microsoft.Build.Framework;
using BlogApplication.Models;
using RequiredAttribute = System.ComponentModel.DataAnnotations.RequiredAttribute;


namespace BlogApplication.Models
{
    public class Kullanici
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]

        public string Ad { get; set; }


        [Required, MaxLength(50)]

        public string Soyad { get; set; }

        [Required, EmailAddress]

        public string Email { get; set; }

        [Required]

        public string Sifre { get; set; }

        public string Rol {  get; set; }
    }
}
