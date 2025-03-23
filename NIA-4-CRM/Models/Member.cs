using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;

namespace NIA_4_CRM.Models
{
    public class Member : IValidatableObject
    {
        public int ID { get; set; }

        [Display(Name = "Member Name")]
        [Required(ErrorMessage = "You cannot leave the member name blank.")]
        [MaxLength(100, ErrorMessage = "Member name cannot be more than 100 characters long.")]
        public string MemberName { get; set; }

        [Display(Name = "Join Date")]
        [Required(ErrorMessage = "Join date is required.")]
        //[DisplayFormat(DataFormatString = "{0:MMMM, dd yyyy}", ApplyFormatInEditMode = true)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [DataType(DataType.Date)]
        public DateTime MemberJoinDate { get; set; } = DateTime.Now;

        [Display(Name = "Member Size")]
        [Required(ErrorMessage = "Member size is required.")]
		[Range(0, int.MaxValue, ErrorMessage = "Member size cannot be negative.")]
		public int? MemberSize { get; set; } = null;

        [Display(Name = "Member Logo")]
        public string? MemberLogo { get; set; }

        [Display(Name = "Website")]
        [Url(ErrorMessage = "Please enter a valid website URL (e.g., https://example.com)")]
        public string? MemberWebsite { get; set; }

        [Display(Name = "City")]
        [Required(ErrorMessage = "City is required.")]
        public string MemberCity { get; set; }

        [Display(Name = "Province")]
        [Required(ErrorMessage = "Province is required.")]
        public string Province { get; set; }
        [Display(Name = "Street")]
        [Required(ErrorMessage = "Street is required.")]
        public string MemberStreet { get; set; }

        [Display(Name = "Postal Code")]
        [Required(ErrorMessage = "Postal Code is required.")]
        [RegularExpression(@"^[A-Za-z]\d[A-Za-z][ -]?\d[A-Za-z]\d$", ErrorMessage = "Invalid postal code.")]
        public string MemberPostalCode { get; set; }

        [Display(Name = "Notes")]
        public string? MemberNote { get; set; }

		//[Display(Name = "Mem. Type")]
		//[Required(ErrorMessage = "You must select the membership type.")]
		//public int MembershipID { get; set; }
		//public Membership? Membership { get; set; }

		[Display(Name = "Contacts")]
		public ICollection<MemberContact> MemberContacts { get; set; } = new HashSet<MemberContact>();
        [Display(Name = "Archived")]
        public bool IsArchived { get; set; } = false;


        //display name for member Naics
        [Display(Name = "NAICS Code")]
        public ICollection<MemberNAICSCode> MemberNAICSCodes { get; set; } = new HashSet<MemberNAICSCode>();

		[Display(Name = "Membership")]
		public ICollection<MemberMembership> MemberMemberships { get; set; } = new HashSet<MemberMembership>();

		public ICollection<CancelledMember> CancelledMembers { get; set; } = new HashSet<CancelledMember>();


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
           
        {
       
          
            if (MemberSize <= 0)
            {
                yield return new ValidationResult("The member size can't be less than or equal to zero.", new[] { "MemberSize" });
            }

            if (MemberNAICSCodes.Count == 0)
            {
                yield return new ValidationResult("At least one NAICS Code is required.", new[] { nameof(MemberNAICSCodes) });
            }

            if (MemberMemberships.Count == 0)
            {
                yield return new ValidationResult("At least one Membership is required.", new[] { nameof(MemberMemberships) });
            }
            if(Province.Length <= 0)
            {
                yield return new ValidationResult("Please Select the proper name of province", new[] { nameof(Province) });
            }
            
        }
    }
}
