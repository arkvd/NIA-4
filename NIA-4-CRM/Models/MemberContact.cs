using System.ComponentModel.DataAnnotations;

namespace NIA_4_CRM.Models
{
    public class MemberContact
    {
  
        public int MemberID { get; set; } 
        public Member? Member { get; set; }

       
        public int ContactID { get; set; }
        public Contact? Contact { get; set; }
    }
}
