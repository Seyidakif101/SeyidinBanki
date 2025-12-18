using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using SeyidBank.cONNECTIONS;
using SeyidBank.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SeyidBank.Context
{
        public class AppDbConext : DbContext
        {
            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseSqlServer(Connectionstrings.Connectionstring);
                base.OnConfiguring(optionsBuilder);
            }

            public DbSet<CreditType> creditTypes { get; set; }
            public DbSet<Credit> Credits { get; set; }

        }
}
