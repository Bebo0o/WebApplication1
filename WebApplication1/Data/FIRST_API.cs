using Microsoft.EntityFrameworkCore;
using System.Numerics;
using WebApplication1.Model;

namespace WebApplication1.Data
{
    public class FIRST_API: DbContext
    {
        public FIRST_API(DbContextOptions<FIRST_API> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<lessons>().HasData(
                new lessons
                {
                    ID = 1,
                    title = "The Great Gatsby",
                    project = "p1",
                    department = "A",
                    segment ="s",
                    vendor ="s",
                    client = "s",
                    contact = "s"

                },
                new lessons
                {
                    ID = 2,
                    title = "The Gatsby",
                    project = "p2",
                    department = "B",
                    segment = "sf",
                    vendor = "f",
                    client = "f",
                    contact = "fw"
                },
                new lessons
                {
                    ID = 3,
                    title = "The Great Gatsby",
                    project = "F. Scott Fitzgerald",
                    department = "1925",
                    segment = "",
                    vendor = "",
                    client = "",
                    contact = ""
                },
                new lessons
                {
                    ID = 4,
                    title = "",
                    project = "F. Scott Fitzgerald",
                    department = "1925",
                    segment = "",
                    vendor = "",
                    client = "",
                    contact = ""
                },
                new lessons
                {
                    ID = 5,
                    title = "The Great Gatsby",
                    project = "F. Scott Fitzgerald",
                    department = "1925",
                    segment = "",
                    vendor = "",
                    client = "",
                    contact = ""
                }
                );
        }
        public DbSet<Model.lessons> Lessons { get; set; }
    }
}

