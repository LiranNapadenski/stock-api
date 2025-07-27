using System;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Data
{

    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions DbContextOptions) : base(DbContextOptions)
        {

        }

        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Comment> comments{ get; set; }
    }

}