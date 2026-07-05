using CoffeManager.Data;
using CoffeManager.Models;

public static class SeedData
{
    public static void Initialize(CafeDbContext context)
    {
        // 👉 Nếu đã có data thì bỏ qua
        if (context.Branches.Any()) return;

        // =========================
        // 🏢 BRANCHES
        // =========================
        var branches = new List<Branch>
        {
            new Branch { Name = "Chi nhánh Quận 1", Address = "123 Lê Lợi, Q1" },
            new Branch { Name = "Chi nhánh Thủ Đức", Address = "45 Võ Văn Ngân, TP Thủ Đức" }
        };

        context.Branches.AddRange(branches);
        context.SaveChanges();

        // =========================
        // 🪑 TABLES
        // =========================
        var tables = new List<CafeTable>
        {
            new CafeTable { BranchId = 1, Name = "Bàn 1", Status = "Empty" },
            new CafeTable { BranchId = 1, Name = "Bàn 2", Status = "Empty" },
            new CafeTable { BranchId = 1, Name = "Bàn 3", Status = "Empty" },

            new CafeTable { BranchId = 2, Name = "Bàn 1", Status = "Empty" },
            new CafeTable { BranchId = 2, Name = "Bàn 2", Status = "Empty" }
        };

        context.CafeTables.AddRange(tables);

        // =========================
        // 🍽 MENU
        // =========================
        var menu = new List<MenuItem>
        {
            new MenuItem { BranchId = 1, Name = "Cà phê đen", Price = 25000 },
            new MenuItem { BranchId = 1, Name = "Cà phê sữa", Price = 30000 },
            new MenuItem { BranchId = 1, Name = "Trà đào", Price = 35000 },

            new MenuItem { BranchId = 2, Name = "Bạc xỉu", Price = 32000 },
            new MenuItem { BranchId = 2, Name = "Matcha latte", Price = 45000 }
        };

        context.MenuItems.AddRange(menu);

        // =========================
        // 📦 INVENTORY
        // =========================
        var inventory = new List<Inventory>
        {
            new Inventory { ItemName = "Cà phê hạt", Quantity = 100, Unit = "kg" },
            new Inventory { ItemName = "Sữa", Quantity = 200, Unit = "lít" },
            new Inventory { ItemName = "Trà", Quantity = 150, Unit = "kg" }
        };

        context.Inventories.AddRange(inventory);

        // =========================
        // 💸 EXPENSES
        // =========================
        var expenses = new List<Expense>
        {
            new Expense { Title = "Tiền điện", Amount = 3000000, Category = "Electricity" },
            new Expense { Title = "Tiền thuê mặt bằng", Amount = 15000000, Category = "Rent" },
            new Expense { Title = "Lương nhân viên", Amount = 20000000, Category = "Salary" }
        };

        context.Expenses.AddRange(expenses);

        context.SaveChanges();
    }
}