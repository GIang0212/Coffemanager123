namespace CoffeManager.Models
{
    public class Expense
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string Category { get; set; } // Electricity, Salary, Rent, Other
    }
}
