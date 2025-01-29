using static Azure.Core.HttpHeader;
using System.ComponentModel.DataAnnotations;

namespace NIA_4_CRM.Models
{
    public class MemberNAICSCode
    {
		public int MemberID { get; set; }
        public Member? Member { get; set; }

        public int NAICScodeID { get; set; }
        public NAICSCode? NAICSCode { get; set; }
    }
}
