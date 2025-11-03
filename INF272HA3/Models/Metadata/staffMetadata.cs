using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace INF272HA3.Models.Metadata

//Franky Liu u24673898
//validation for the staff
{
    [MetadataType(typeof(staffMetadata))]
    public partial class staff
    {
    }

    public class staffMetadata
    {
        [Key]
        public int staff_id { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [Display(Name = "First Name")]
        [StringLength(50)]
        public string first_name { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [Display(Name = "Last Name")]
        [StringLength(50)]
        public string last_name { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string email { get; set; }

        [Phone]
        [Display(Name = "Phone Number")]
        public string phone { get; set; }

        [Display(Name = "Active")]
        public byte active { get; set; }

        [Display(Name = "Store")]
        public int store_id { get; set; }

        [Display(Name = "Manager")]
        public int? manager_id { get; set; }
    }
}