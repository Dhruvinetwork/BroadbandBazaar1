using System.ComponentModel.DataAnnotations;

public class OttEnquiryViewModel
{
    [Required]
    [Display(Name = "OTT Platform")]
    public string OttPlatform { get; set; }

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
}