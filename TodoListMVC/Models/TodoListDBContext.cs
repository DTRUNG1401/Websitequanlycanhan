using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace TodoListMVC.Models
{
    public partial class TodoListDBContext : DbContext
    {
        static TodoListDBContext()
        {
            // Không để EF tự tạo / sửa database (không dùng Migrations)
            Database.SetInitializer<TodoListDBContext>(null);
        }

        public TodoListDBContext()
            : base("name=TodoListDBContext")
        {
        }

        public virtual DbSet<Account> Accounts { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<TodoItem> TodoItems { get; set; }
        public virtual DbSet<SubTask> SubTasks { get; set; }
        public virtual DbSet<ProductType> ProductTypes { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<ShopOrder> ShopOrders { get; set; }
        public virtual DbSet<OrderDetail> OrderDetails { get; set; }
        public virtual DbSet<ServicePlan> ServicePlans { get; set; }
        public virtual DbSet<Subscription> Subscriptions { get; set; }
        public virtual DbSet<SupportTicket> SupportTickets { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            modelBuilder.Entity<Account>()
                .HasMany(a => a.Categories)
                .WithRequired(c => c.Account)
                .HasForeignKey(c => c.AccountId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Category>()
                .HasMany(c => c.TodoItems)
                .WithRequired(t => t.Category)
                .HasForeignKey(t => t.CategoryId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<TodoItem>()
                .HasMany(t => t.SubTasks)
                .WithRequired(s => s.TodoItem)
                .HasForeignKey(s => s.TodoId)
                .WillCascadeOnDelete(true);

            // Khớp kiểu varchar (không Unicode) với script SQL
            modelBuilder.Entity<Account>().Property(a => a.Password).IsUnicode(false);
            modelBuilder.Entity<Account>().Property(a => a.Salt).IsUnicode(false);
            modelBuilder.Entity<Category>().Property(c => c.Color).IsUnicode(false);
            modelBuilder.Entity<ShopOrder>().Property(o => o.Phone).IsUnicode(false);

            // Cửa hàng
            modelBuilder.Entity<ProductType>()
                .HasMany(t => t.Products)
                .WithRequired(p => p.ProductType)
                .HasForeignKey(p => p.ProductTypeId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Account>()
                .HasMany(a => a.ShopOrders)
                .WithRequired(o => o.Account)
                .HasForeignKey(o => o.AccountId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<ShopOrder>()
                .HasMany(o => o.OrderDetails)
                .WithRequired(d => d.ShopOrder)
                .HasForeignKey(d => d.OrderId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Product>()
                .HasMany(p => p.OrderDetails)
                .WithRequired(d => d.Product)
                .HasForeignKey(d => d.ProductId)
                .WillCascadeOnDelete(false);

            // Dịch vụ: đăng ký gói và yêu cầu hỗ trợ
            modelBuilder.Entity<Account>()
                .HasMany(a => a.Subscriptions)
                .WithRequired(s => s.Account)
                .HasForeignKey(s => s.AccountId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<ServicePlan>()
                .HasMany(p => p.Subscriptions)
                .WithRequired(s => s.ServicePlan)
                .HasForeignKey(s => s.PlanId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Account>()
                .HasMany(a => a.SupportTickets)
                .WithRequired(t => t.Account)
                .HasForeignKey(t => t.AccountId)
                .WillCascadeOnDelete(true);

            // Tiền VND không có phần lẻ: DECIMAL(18,0)
            modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 0);
            modelBuilder.Entity<ShopOrder>().Property(o => o.TotalAmount).HasPrecision(18, 0);
            modelBuilder.Entity<OrderDetail>().Property(d => d.UnitPrice).HasPrecision(18, 0);
            modelBuilder.Entity<ShopOrder>().Property(o => o.DiscountAmount).HasPrecision(18, 0);
            modelBuilder.Entity<ServicePlan>().Property(p => p.Price).HasPrecision(18, 0);
            modelBuilder.Entity<Subscription>().Property(s => s.Price).HasPrecision(18, 0);
        }
    }
}
