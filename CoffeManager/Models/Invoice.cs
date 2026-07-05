namespace CoffeManager.Models
{
    public class Invoice
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public DateTime PaidAt { get; set; } = DateTime.Now;

        public decimal Total { get; set; }
        public string PaymentMethod { get; set; } // Cash | Card | QR
    }
}
