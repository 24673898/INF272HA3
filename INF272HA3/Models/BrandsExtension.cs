// BrandsExtension.cs

using System.ComponentModel.DataAnnotations;
//u24673898
//Franky Liu 
namespace INF272HA3.Models
{
    //  partial class extends the auto-generated 'brands' class
    public partial class brands
    {
        // Add  non-database-mapped property to hold the local image filename
        [Display(Name = "Brand Logo")]
        public string ImageFileName { get; set; }
    }
}   