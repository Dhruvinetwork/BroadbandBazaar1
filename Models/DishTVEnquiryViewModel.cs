using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Web.Mvc;
using BroadbandBazaar.Models;
public class DishTVEnquiryViewModel
{
    [Required]
    [Display(Name = "Dish Operator")]
    public string DishOperator { get; set; }

    [Required]
    [Display(Name = "Type Of Enquiry")]
    public string TypeOfEnquiry { get; set; }

    [Required]
    [Display(Name = "Customer Name")]
    public string CustomerName { get; set; }

    [Required]
    [Phone]
    [Display(Name = "Mobile")]
    public string Mobile { get; set; }

    [Required]
    [Display(Name = "Pin Code")]
    public string PinCode { get; set; }
    [Required]
    [Display(Name = "Address")]
    public string Address { get; set; }
}