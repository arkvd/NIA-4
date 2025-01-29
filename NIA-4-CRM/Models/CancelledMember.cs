using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace NIA_4_CRM.Models
{
    public class CancelledMember
    {
        public int ID { get; set; }

        [Display(Name = "Cancellation Reason")]
        [Required(ErrorMessage = "Cancellation reason is required.")]
        public string CancellationReason { get; set; }

        [Display(Name = "Cancellation Date")]
        [Required(ErrorMessage = "Cancellation date is required.")]
        public DateTime CancellationDate { get; set; }

        [Display(Name = "Member")]
        public int MemberID { get; set; }
        public Member Member { get; set; }
    }
}
