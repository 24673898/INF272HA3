    using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace INF272HA3.Models
{
    //Franky Liu u24673898
    //validation for the product
    [MetadataType(typeof(productsMetadata))]
    public partial class products
    {
    }

    public class productsMetadata
    {
        [Key]
        [Display(Name = "Product ID")]
        public int product_id { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [Display(Name = "Product Name")]
        [StringLength(255, ErrorMessage = "Product name cannot exceed 255 characters")]
        public string product_name { get; set; }

        [Required(ErrorMessage = "Brand is required")]
        [Display(Name = "Brand")]
        public int brand_id { get; set; }

        [Required(ErrorMessage = "Category is required")]
        [Display(Name = "Category")]
        public int category_id { get; set; }

        [Required(ErrorMessage = "Model year is required")]
        [Display(Name = "Model Year")]
        [Range(1900, 2100, ErrorMessage = "Please enter a valid year between 1900 and 2100")]
        public short model_year { get; set; }

        [Required(ErrorMessage = "List price is required")]
        [Display(Name = "List Price")]
        [DataType(DataType.Currency)]
        [Range(0.01, 999999.99, ErrorMessage = "Price must be between $0.01 and $999,999.99")]
        [DisplayFormat(DataFormatString = "{0:C2}", ApplyFormatInEditMode = false)]
        public decimal list_price { get; set; }
    }
}