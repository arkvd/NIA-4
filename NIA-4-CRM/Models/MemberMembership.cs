namespace NIA_4_CRM.Models
{
    public class MemberMembership
    {
        public int MemberID { get; set; }
        public Member? Member { get; set; }

        public int MembershipID { get; set; }
        public Membership? Membership { get; set; }
    }
}
