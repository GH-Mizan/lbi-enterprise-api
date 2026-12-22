using Abp.Zero.EntityFrameworkCore;
using AutoMapper.Execution;
using LbI.Authorization.Roles;
using LbI.Authorization.Users;
using LbI.Entities;
using LbI.MultiTenancy;
using Microsoft.EntityFrameworkCore;

namespace LbI.EntityFrameworkCore;

public class LbIDbContext : AbpZeroDbContext<Tenant, Role, User, LbIDbContext>
{
    /* Define a DbSet for each entity of the application */

    public LbIDbContext(DbContextOptions<LbIDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Inventory> Inventories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductHistory> ProductHistories { get; set; }
    public DbSet<StockPoint> StockPoints { get; set; }
    public DbSet<DailyCash> DailyCashes { get; set; }
    public DbSet<Purchase> Purchases { get; set; }
    public DbSet<PurchaseDetail> PurchaseDetails { get; set; }
    public DbSet<DuePaymentHistory> DuePaymentHistories { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<SaleDetail> SalesDetials { get; set; }
    public DbSet<DueReceivedHistory> DueReceivedHistories { get; set; }
    public DbSet<LbiSetting> LbiSettings { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Designation> Designations { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<ProductTransfer> ProductTransfers { get; set; }
    public DbSet<CustomerPrice> CustomerPrices { get; set; }

    public DbSet<VirtualItem> VirtualItems { get; set; }
    public DbSet<VirtualInventory> VirtualInventories { get; set; }
    public DbSet<VirtualStock> VirtualStocks { get; set; }
    public DbSet<VirtualStockDetail> VirtualStockDetails { get; set; }

    public DbSet<SalesOrder> SalesOrders { get; set; }

    public DbSet<Salary> Salaries { get; set; }
    public DbSet<SalaryAdvance> SalaryAdvances { get; set; }
    public DbSet<SalaryAdvanceHistory> SalaryAdvanceHistories { get; set; }
    public DbSet<AccountHead> AccountHeads { get; set; }
    public DbSet<Voucher> Vouchers { get; set; }
    public DbSet<AdditionalPartiesAdvance> AdditionalPartiesAdvances { get; set; }

    public DbSet<DailyCashIncomeDetail> DailyCashIncomeDetails { get; set; }
    public DbSet<DailyCashExpenseDetail> DailyCashExpenseDetails { get; set; }
    public DbSet<DailyCashAdvanceDetail> DailyCashAdvanceDetails { get; set; }
    public DbSet<DailyCashDayEndDetail> DailyCashDayEndDetails { get; set; }

    public DbSet<ManualDailyCash> ManualDailyCashes { get; set; }
    public DbSet<ManualDailyCashIncomeDetail> ManualDailyCashIncomeDetails { get; set; }
    public DbSet<ManualDailyCashExpenseDetail> ManualDailyCashExpenseDetails { get; set; }

    public DbSet<SalaryBreakdown> SalaryBreakdowns { get; set; }
    public DbSet<SalaryBreakdownDetails> SalaryBreakdownDetails { get; set; }
    public DbSet<CurrentSalary> CurrentSalaries { get; set; }
    public DbSet<CurrentSalaryHistory> CurrentSalaryHistories { get; set; }
    public DbSet<SalaryMaster> SalaryMasters { get; set; }
    public DbSet<SalaryDetails> SalaryDetails { get; set; }

}
