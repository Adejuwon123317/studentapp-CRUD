using System.ComponentModel.DataAnnotations;

namespace StudentApp.Models
{
    public class Student
    {
        public int Id { get; set; }
        [Display(Name ="First Name")]
        [Required,StringLength(50)]
        public string FirstName { get; set; }
        [Display(Name = "Laxst Name")]
        [Required, StringLength(50)]
        public string LastName { get; set; }
        [Required]
        [Range(18,120)]
        public int Age { get; set; }

    }
}
