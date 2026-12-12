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
        public virtual DbSet<CategoryShare> CategoryShares { get; set; }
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

            // Chia sẻ danh sách: xóa danh sách thì xóa luôn các lượt chia sẻ.
            // Phía tài khoản không xóa dây chuyền (SQL Server không cho hai đường xóa cùng tới một bảng),
            // nên trước khi xóa tài khoản phải xóa các lượt chia sẻ của tài khoản đó.
            modelBuilder.Entity<Category>()
                .HasMany(c => c.Shares)
                .WithRequired(s => s.Category)
                .HasForeignKey(s => s.CategoryId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Account>()
                .HasMany(a => a.CategoryShares)
                .WithRequired(s => s.Account)
                .HasForeignKey(s => s.AccountId)
                .WillCascadeOnDelete(false);

            // Khớp kiểu varchar (không Unicode) với script SQL
            modelBuilder.Entity<Account>().Property(a => a.Password).IsUnicode(false);
            modelBuilder.Entity<Account>().Property(a => a.Salt).IsUnicode(false);
            modelBuilder.Entity<Category>().Property(c => c.Color).IsUnicode(false);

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
            modelBuilder.Entity<ServicePlan>().Property(p => p.Price).HasPrecision(18, 0);
            modelBuilder.Entity<Subscription>().Property(s => s.Price).HasPrecision(18, 0);
        }
    }
}
