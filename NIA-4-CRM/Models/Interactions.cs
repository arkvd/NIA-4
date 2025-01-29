using System.ComponentModel.DataAnnotations;

namespace NIA_4_CRM.Models
{
    public class Interactions
    {
        public int ID { get; set; }

        [Display(Name = "Interaction Date")]
        [Required(ErrorMessage = "Interaction date is required.")]
        public DateTime InteractionDate { get; set; }

        [Display(Name = "Details")]
        [Required(ErrorMessage = "Interaction details are required.")]
        public string InteractionDetails { get; set; }

        [Display(Name = "Opportunity")]
        public int OpportunityID { get; set; }
        public Opportunity? Opportunity { get; set; }
    }
}
