using System.ComponentModel.DataAnnotations;

namespace NIA_4_CRM.Models
{
    public class Opportunity
    {
        public int ID { get; set; }

        [Display(Name = "Company Name")]
        [Required(ErrorMessage = "Opportunity name is required.")]
        public string OpportunityName { get; set; }

        [Display(Name = "Priority")]
        public string OpportunityPriority { get; set; }

        [Display(Name = "Next Steps")]
        public string? OpportunityNextSteps { get; set; }

        [Display(Name = "Last Contact")]
        public DateTime? OpportunityLastContact { get; set; }

        [Display(Name = "Company Email")]
        public string OpportunityEmail { get; set; }

        [Display(Name = "Company Phone Number")]
        public string OpportunityPhone { get; set; }


        [Display(Name = "Opportunity Status")]
        public int OpportunityStatusID { get; set; }
        public OpportunityStatus? OpportunityStatus { get; set; }
    }
}
