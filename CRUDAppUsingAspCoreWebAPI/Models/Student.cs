using System.ComponentModel.DataAnnotations;

namespace CRUDAppUsingAspCoreWebAPI.Models
{
    public class Student
    {
        public int studentId { get; set; }

        [Required]
        public string studentName { get; set; }
        [Required]
        public string studentGender { get; set; }
        [Required]
        public int studentAge { get; set; }
        [Required]
        public int studentStansard { get; set; }
    }
}
