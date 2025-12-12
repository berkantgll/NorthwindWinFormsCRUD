using Project.entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Text;

namespace Project
{
    using System.Data.Entity;

    public class NorthwindContext : DbContext
    {
        public NorthwindContext()
            : base(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\fb_be\Downloads\Northwind.MDF;Integrated Security=True;Connect Timeout=30;")
    
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}




  
