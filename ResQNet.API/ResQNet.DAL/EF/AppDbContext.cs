using Microsoft.EntityFrameworkCore;
using ResQNet.DAL.EF;
using ResQNet.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.DAL.EF
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
    }
}