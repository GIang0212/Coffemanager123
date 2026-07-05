namespace CoffeManager.Models
{
    public class MenuItem
    {
        public int Id { get; set; }
        public int BranchId { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }
    }
}
