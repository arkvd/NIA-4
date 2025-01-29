using System.ComponentModel.DataAnnotations;

namespace NIA_4_CRM.Models
{
    public class ContactEmailType
    {
        public int ID { get; set; }

        [Display(Name = "Email Type")]
        [Required(ErrorMessage = "Email type is required.")]
        public string ContactEmailTypeName { get; set; }
    }
}
