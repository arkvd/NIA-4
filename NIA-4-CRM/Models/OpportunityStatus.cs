using System.ComponentModel.DataAnnotations;

namespace NIA_4_CRM.Models
{
    public class OpportunityStatus
    {
        public int ID { get; set; }

        [Display(Name = "Status")]
        [Required(ErrorMessage = "Status is required.")]
        public string? Status { get; set; }
    }
}
