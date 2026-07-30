using System;
using BankXYZ.Models;
using Microsoft.EntityFrameworkCore;

namespace BankXYZ.Data;

public class BankContext : DbContext
{
	public BankContext(DbContextOptions<BankContext> options) : base(options)
	{
	}

	public DbSet<User> Users { get; set; }
	public DbSet<Account> Accounts { get; set; }
	public DbSet<Transaction> Transactions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().ToTable("Users");
        modelBuilder.Entity<Account>().ToTable("Accounts");
        modelBuilder.Entity<Transaction>().ToTable("Transactions");
    }

}

