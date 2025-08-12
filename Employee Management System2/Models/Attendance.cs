namespace Employee_Management_System2.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; } // Optional for display
        public DateTime Date { get; set; }
        public string Status { get; set; }
    }
}
