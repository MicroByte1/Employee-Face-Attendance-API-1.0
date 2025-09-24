using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MobileApi.Entities;

namespace MobileApi.Data
{
    public class ApplicationContext : IdentityDbContext<User>
    {

        public DbSet<User> Users { get; set; }

        public DbSet<Person> Persons { get; set; }

        public DbSet<PersonSign> PersonSigns { get; set; }

        public DbSet<PersonAttendance> Attendances { get; set; }

        public DbSet<PersonLeave> Leaves { get; set; }


        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Person>().ToTable("Persons");
            modelBuilder.Entity<PersonSign>().ToTable("PersonSigns");
            modelBuilder.Entity<PersonAttendance>().ToTable("Attendances");
            modelBuilder.Entity<PersonLeave>().ToTable("Leaves");




            modelBuilder.Entity<Person>()
                .HasOne(x => x.User)
                .WithOne(x => x.Person)
                .HasForeignKey<User>(x => x.PersonId);


            modelBuilder.Entity<PersonSign>()
                .HasOne(x => x.Person)
                .WithMany(x => x.PersonSigns)
                .HasForeignKey(x => x.PersonId)
                .OnDelete(DeleteBehavior.Cascade);
        }


    }
}
