using System.ComponentModel.DataAnnotations;

public class InternetEnquiryViewModel
{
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