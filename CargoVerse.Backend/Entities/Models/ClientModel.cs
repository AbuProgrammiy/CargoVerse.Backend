namespace CargoVerse.Backend.Entities.Models
{
    public class ClientModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phonenumber { get; set; }
        public string ShippingFrom { get; set; }
        public string ShippingTo { get; set; }
        public string Comment { get; set; }
    }
}
