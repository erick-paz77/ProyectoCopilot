using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Enterprise.Api.Data
{
    public class AdventureWorksDbContext : DbContext
    {
        public AdventureWorksDbContext(DbContextOptions<AdventureWorksDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<EmployeeDepartmentHistory> EmployeeDepartmentHistories { get; set; }
        public DbSet<SalesOrderHeader> SalesOrderHeaders { get; set; }
        public DbSet<SalesOrderDetail> SalesOrderDetails { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<SalesPerson> SalesPersons { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductInventory> ProductInventories { get; set; }
        public DbSet<WorkOrder> WorkOrders { get; set; }
        public DbSet<ProductSubcategory> ProductSubcategories { get; set; }
        public DbSet<Person> Persons { get; set; }
        public DbSet<BusinessEntity> BusinessEntities { get; set; }
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<Location> Locations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Composite key for EmployeeDepartmentHistory
            modelBuilder.Entity<EmployeeDepartmentHistory>()
                .HasKey(e => new { e.BusinessEntityId, e.StartDate, e.DepartmentId, e.ShiftId });
            // Composite key for ProductInventory
            modelBuilder.Entity<ProductInventory>()
                .HasKey(p => new { p.ProductId, p.LocationId });
            // Composite key for SalesOrderDetail
            modelBuilder.Entity<SalesOrderDetail>()
                .HasKey(s => new { s.SalesOrderId, s.SalesOrderDetailId });
            // Set schema for Employee
            modelBuilder.Entity<Employee>().ToTable("Employee", "HumanResources");
            // Set schema for Department
            modelBuilder.Entity<Department>().ToTable("Department", "HumanResources");
            // Set schema for EmployeeDepartmentHistory
            modelBuilder.Entity<EmployeeDepartmentHistory>().ToTable("EmployeeDepartmentHistory", "HumanResources");
            // Set schema for Shift
            modelBuilder.Entity<Shift>().ToTable("Shift", "HumanResources");
            // Set schema for SalesOrderHeader
            modelBuilder.Entity<SalesOrderHeader>().ToTable("SalesOrderHeader", "Sales");
            // Set schema for SalesOrderDetail
            modelBuilder.Entity<SalesOrderDetail>().ToTable("SalesOrderDetail", "Sales");
            // Set schema for Customer
            modelBuilder.Entity<Customer>().ToTable("Customer", "Sales");
            // Set schema for SalesPerson
            modelBuilder.Entity<SalesPerson>().ToTable("SalesPerson", "Sales");
            // Set schema for Product
            modelBuilder.Entity<Product>().ToTable("Product", "Production");
            // Set schema for ProductInventory
            modelBuilder.Entity<ProductInventory>().ToTable("ProductInventory", "Production");
            // Set schema for WorkOrder
            modelBuilder.Entity<WorkOrder>().ToTable("WorkOrder", "Production");
            // Set schema for ProductSubcategory
            modelBuilder.Entity<ProductSubcategory>().ToTable("ProductSubcategory", "Production");
            // Set schema for Person
            modelBuilder.Entity<Person>().ToTable("Person", "Person");
            // Set schema for BusinessEntity
            modelBuilder.Entity<BusinessEntity>().ToTable("BusinessEntity", "Person");
            // Set schema for Location
            modelBuilder.Entity<Location>().ToTable("Location", "Production");
        }
    }
}