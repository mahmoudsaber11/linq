namespace ConsoleApp1322
{
    public class Customer
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }
        public Order[] Orders { get; set; }

        public Customer(string id, string name)
        {
            Id = id;
            Name = name;
            Orders = new Order[10];
        }

        public Customer() { }

        public override string ToString()
            => $"{Id}, {Name}, {Address}, {City}, {Region}, {PostalCode}, {Country}";
    }

}
