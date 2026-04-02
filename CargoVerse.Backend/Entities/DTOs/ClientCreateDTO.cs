namespace CargoVerse.Backend.Entities.DTOs
{
    public class ClientCreateDTO
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phonenumber { get; set; }
        public string ShippingFrom { get; set; }
        public string ShippingTo { get; set; }
        public string Comment { get; set; }
    }
}
