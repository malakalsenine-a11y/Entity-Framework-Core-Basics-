using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projerct01
{
    public class AppDbContext : DbContext
    {
        public DbSet <Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
             "Server=.;Database=CompanyDB;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }

    }
