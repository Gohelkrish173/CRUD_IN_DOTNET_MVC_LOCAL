using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DemoCRUD_Practice.Models
{
    public class UserModel
    {
        [Key]
        public int? UserID { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        [StringLength(10)]
        public string MobileNo {  get; set; }
        public string Gender { get; set; }
        public List<HobbyOption> Hobbies { get; set; } = new List<HobbyOption>(); // prevent Null
        public DateTime BirthDate {  get; set; }
        public int CustomerID { get; set; }
        public string? CustomerName { get; set; }

    }

    public class HobbyOption
    {
        public string Name { get; set; }
        public bool IsSelected { get; set; }
    }

    public class CustomerDropDown
    {
        public int CustomerID { get; set; }
        public string Name { get; set; }
    }
}
