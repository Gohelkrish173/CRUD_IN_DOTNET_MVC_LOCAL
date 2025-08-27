using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DemoCRUD_Practice.Models
{
    public class StateModel
    {
        public int? StateID { get; set; }
        [Required]
        public string StateName { get; set; }
        [Required]
        [StringLength(3)]
        public string StateCode {  get; set; }
        [Required(ErrorMessage ="ContryID Must be Provided.")]
        public int CountryID { get; set; }
    }
}
