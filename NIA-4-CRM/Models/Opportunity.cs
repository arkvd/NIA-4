using System.ComponentModel.DataAnnotations;

namespace NIA_4_CRM.Models
{
    public class Opportunity
    {
        public int ID { get; set; }

        #region Summary Properties


        [Display(Name = "Phone")]
        public string PhoneFormat
        {
            get
            {
                if (string.IsNullOrWhiteSpace(OpportunityPhone) || OpportunityPhone.Length < 10)
                {
                    return string.Empty; // Return an empty string or handle it as needed
                }

                return $"({OpportunityPhone.Substring(0, 3)}) {OpportunityPhone.Substring(3, 3)}-{OpportunityPhone.Substring(6, 4)}";
            }
        }

        #endregion

        [Display(Name = "Company Name")]
        [Required(ErrorMessage = "Opportunity name is required.")]
        [StringLength(100, ErrorMessage = "Opportunity name cannot exceed 100 characters.")]
        public string OpportunityName { get; set; }

        [Display(Name = "Company Email")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Please enter a valid email address (e.g., example@domain.com).")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string? OpportunityEmail { get; set; }

        [Display(Name = "Company Phone Number")]
        [Phone(ErrorMessage = "Invalid phone number.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digits.")]
        public string? OpportunityPhone { get; set; }

        [Display(Name = "Notes")]
        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
        public string? OpportunityNote { get; set; }

        [Display(Name = "Opportunity Status")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid opportunity status.")]
        public int OpportunityStatusID { get; set; }

        [Display(Name = "Archived")]
        public bool IsArchived { get; set; } = false;

        public OpportunityStatus? OpportunityStatus { get; set; }
    }
}
