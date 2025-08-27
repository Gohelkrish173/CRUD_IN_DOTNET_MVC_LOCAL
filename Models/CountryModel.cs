using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DemoCRUD_Practice.Models
{
    public class CountryModel
    {
        public int? CountryID { get; set; }

        [Required]
        public string CountryName { get; set; }

        [Required]
        [StringLength(3)]
        public string CountryCode { get; set; }
    }

    public class CountryDropDownModel
    {
        public int? CountryID { get; set; }

        [Required]
        public string CountryName { get; set; }
    }
}
