using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace NIA_4_CRM.Models
{
    public class Contact
    {
        public int ID { get; set; }

        #region Summary Properties

        [Display(Name = "Full Name")]
        public string FullFormalName
        {
            get
            {
                return ContactLastName + " " + ContactFirstName;
            }
        }

        [Display(Name = "Phone")]
        public string PhoneFormatted => "(" + ContactPhone.Substring(0, 3) + ") "
         + ContactPhone.Substring(3, 3) + "-" + ContactPhone[6..];

        #endregion

        [Display(Name = "First Name")]
        [Required(ErrorMessage = "First name is required.")]
        [MaxLength(100, ErrorMessage = "First name cannot be more than 100 characters long.")]
        public string ContactFirstName { get; set; }

        [Display(Name = "Last Name")]
        [Required(ErrorMessage = "Last name is required.")]
        [MaxLength(100, ErrorMessage = "Last name cannot be more than 100 characters long.")]
        public string ContactLastName { get; set; }

        [Display(Name = "Phone Number")]
        [Required(ErrorMessage = "Phone number is required.")]
		[RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digits.")]
		public string ContactPhone { get; set; }

        [Display(Name = "Email Address")]
        [Required(ErrorMessage = "Email address is required.")]
		[RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Please enter a valid email address (e.g., example@domain.com).")]
		public string ContactEmail { get; set; }

        [Display(Name = "Department")]
        
        public string? ContactDepartment { get; set; }

		[Display(Name = "Email Type")]
		[ForeignKey("ContactEmailType")]
        public int ContactEmailTypeID { get; set; }
        public ContactEmailType? ContactEmailType { get; set; }

        [Display(Name = "Member Name")]
        public ICollection<MemberContact> MemberContacts { get; set; } = new HashSet<MemberContact>();
       
        [Display(Name = "Archived")]
        public bool IsArchived { get; set; } = false;

        public int CancelledMemberID { get; set; }
        public CancelledMember? CancelledMember { get; set; }

    }
}
