using System.ComponentModel.DataAnnotations;

namespace Employee_Management_System2.Models
{
    public class UserLogin
    {
        [Required(ErrorMessage ="Username must Requried")]
        public string Username {  get; set; }

        [Required(ErrorMessage ="PassWord is Requried")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        public string? Role {  get; set; }
        public string? FirstName {  get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Gender { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Reason { get; set; }
        public string LeaveStatus { get; set; }

        public string Title { get; set; }
        public string Description {  get; set; }
        public string TaskStatus { get; set; }

        public decimal? PreviousSalary { get; set; }
        public decimal? CurrentSalary { get; set; }

        public IFormFile PhotoFile { get; set; }
        public string Photo { get; set; }
    }
}
