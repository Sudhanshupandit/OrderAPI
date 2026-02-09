namespace OrderAPI.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string Item { get; set; }

        public string Category { get; set; }

        public string Address { get; set; }

        public int Price { get; set; }
    }
}
