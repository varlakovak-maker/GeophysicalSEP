namespace GeophysicalSEP.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public Employee()
        {
            FullName = "";
            Position = "";
            Phone = "";
            Email = "";
        }

        public string DisplayName => $"{FullName} ({Position})";
    }
}