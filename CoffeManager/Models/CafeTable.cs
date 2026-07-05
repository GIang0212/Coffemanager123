namespace CoffeManager.Models
{
    public class CafeTable
    {
        public int Id { get; set; }
        public int BranchId { get; set; }
        public string Name { get; set; }
        public string Status { get; set; } // Empty / Occupied
    }
}
