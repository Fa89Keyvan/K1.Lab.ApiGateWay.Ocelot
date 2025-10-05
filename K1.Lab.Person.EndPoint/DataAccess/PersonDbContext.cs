using K1.Lab.PersonApi.EndPoint.Entity;
using Microsoft.EntityFrameworkCore;

namespace K1.Lab.PersonApi.EndPoint.DataAccess;

public sealed class PersonDbContext : DbContext
{
    public PersonDbContext(DbContextOptions options) : base(options)
    {
        
    }

    public DbSet<Person> Persons { get; set; }
}
