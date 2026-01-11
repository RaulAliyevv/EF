using ConsoleApp4.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4.DAL
{
    internal class AppDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("server=DESKTOP-4A1NJ5S;database = StoreTask;trusted_connection=true;integrated security=true;encrypt=false;");
        }

            public DbSet<Order> Orders { get; set; }
            public DbSet<User> Users { get; set; }
            public  DbSet<AppProduct> AppProducts { get; set; }
            public DbSet<Company> Companies { get; set; }
        
    }
}

