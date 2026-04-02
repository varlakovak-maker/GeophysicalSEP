namespace GeophysicalSEP.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string ContactPerson { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public Customer()
        {
            Name = "";
            ContactPerson = "";
            Phone = "";
            Email = "";
        }
    }
}