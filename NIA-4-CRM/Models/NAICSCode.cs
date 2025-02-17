using System.ComponentModel.DataAnnotations;

namespace NIA_4_CRM.Models
{
    public class NAICSCode
    {
        public int ID { get; set; }

        #region Summary Properties

        [Display(Name = "NAICS Code")]
        public string FullNAICSCode
        {
            get
            {
                return NAICSCodeName + " - " + NAICSIndustry;
            }
        }

        #endregion

        [Display(Name = "NAICS Code Name")] 
        [Required(ErrorMessage = "NAICS Code is required.")]
        public string NAICSCodeName { get; set; }

        [Display(Name = "NAIC Industry Name")]
        [Required(ErrorMessage = "Industry name is required.")]
        public string NAICSIndustry { get; set; }

        public ICollection<MemberNAICSCode> MemberNAICSCodes { get; set; } = new HashSet<MemberNAICSCode>();
    }
}
