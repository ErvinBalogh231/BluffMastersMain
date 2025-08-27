using BluffMasters.Application.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BluffMasters.Infrastructure.Persistance
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options) { }

        public DbSet<User> Users { get; set; }


    }
}
