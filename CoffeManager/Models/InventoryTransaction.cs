namespace CoffeManager.Models
{
    public class InventoryTransaction
    {
        public int Id { get; set; }
        public int InventoryId { get; set; }

        public string Type { get; set; } // IN | OUT
        public int Quantity { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
