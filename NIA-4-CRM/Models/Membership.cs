using System.ComponentModel.DataAnnotations;

namespace NIA_4_CRM.Models
{
    public class Membership
    {
        public int ID { get; set; }

        [Display(Name = "Membership Type")]
        [Required(ErrorMessage = "Membership type is required.")]
        public string MembershipType { get; set; }
        public ICollection<MemberMembership> MemberMemberships { get; set; } = new HashSet<MemberMembership>();
    }
}
