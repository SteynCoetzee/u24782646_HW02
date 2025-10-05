using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;


namespace u24782646_HW02.Models
{
    public class RescuePetContext : DbContext
    {
        
        public RescuePetContext() : base("RescuePetContext") { }

        public DbSet<User> Users { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<Adoption> Adoptions { get; set; }
        public DbSet<Donation> Donations { get; set; }
    }
}