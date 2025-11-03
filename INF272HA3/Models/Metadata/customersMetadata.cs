using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

//Franky Liu u24673898
//validation for the customers
namespace INF272HA3.Models
{
    [MetadataType(typeof(customersMetadata))]
    public partial class customers
    {
    }

    public class customersMetadata
    {
        [Key]
        [Display(Name = "Customer ID")]
        public int customer_id { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [Display(Name = "First Name")]
        [StringLength(255, ErrorMessage = "First name cannot exceed 255 characters")]
        public string first_name { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [Display(Name = "Last Name")]
        [StringLength(255, ErrorMessage = "Last name cannot exceed 255 characters")]
        public string last_name { get; set; }

        [Phone(ErrorMessage = "Please enter a valid phone number")]
        [Display(Name = "Phone Number")]
        [StringLength(25)]
        public string phone { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [Display(Name = "Email Address")]
        [StringLength(255)]
        public string email { get; set; }

        [Display(Name = "Street Address")]
        [StringLength(255)]
        public string street { get; set; }

        [Display(Name = "City")]
        [StringLength(255)]
        public string city { get; set; }

        [Display(Name = "State")]
        [StringLength(255)]
        public string state { get; set; }

        [Display(Name = "Zip Code")]
        [StringLength(5, ErrorMessage = "Zip code should be 5 digits")]
        [RegularExpression(@"^\d{5}$", ErrorMessage = "Zip code must be 5 digits")]
        public string zip_code { get; set; }
    }
}