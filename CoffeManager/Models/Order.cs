namespace CoffeManager.Models
{
    public class Order
    {

        public int Id { get; set; }
        public int TableId { get; set; }
        public int BranchId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string Status { get; set; } // Open | Paid | Cancelled
        public decimal TotalAmount { get; set; }
    }
}
