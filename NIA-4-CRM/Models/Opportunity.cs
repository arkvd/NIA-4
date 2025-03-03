using System.ComponentModel.DataAnnotations;

namespace NIA_4_CRM.Models
{
    public class Opportunity
    {
        public int ID { get; set; }

        [Display(Name = "Company Name")]
        [Required(ErrorMessage = "Opportunity name is required.")]
        public string OpportunityName { get; set; }

        [Display(Name = "Company Email")]
        public string? OpportunityEmail { get; set; }

        [Display(Name = "Company Phone Number")]
        public string? OpportunityPhone { get; set; }

        [Display(Name = "Notes")]
        public string? OpportunityNote { get; set; }

        [Display(Name = "Opportunity Status")]
        public int OpportunityStatusID { get; set; }

        [Display(Name = "Archived")]
        public bool IsArchived { get; set; } = false;

        public OpportunityStatus? OpportunityStatus { get; set; }
    }
}
