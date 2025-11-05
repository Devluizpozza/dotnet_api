using Microsoft.EntityFrameworkCore;
namespace Person.Data;
using Person.Models;

public class PersonContext : DbContext{
  //DbSet criação na tabela Person é referencia
  public DbSet<Person> People { get; set; }


  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
  {
    optionsBuilder.UseSqlite("Data Source=person.sqlite");
    base.OnConfiguring(optionsBuilder);
  }
}