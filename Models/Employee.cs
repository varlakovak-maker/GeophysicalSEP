namespace GeophysicalSEP.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }

        public Employee()
        {
            FullName = "";
            Position = "";
        }

        public string DisplayName
        {
            get { return $"{FullName} ({Position})"; }
        }
    }
}