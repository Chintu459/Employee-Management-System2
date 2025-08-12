namespace Employee_Management_System2.Models
{
    public class PaySlips
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Month { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal HRA { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetSalary { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
