namespace Person.Models;

public class Person
{
  public Person(String name)
  {
    Id = Guid.NewGuid();
    Name = name;
  }
  public Guid Id { get; init; }
  public String Name { get; private set; }

  public void changeName(string name)
  {
    Name = name;
  }
  
  public void setInactive()
  {
    Name = "Inactived";
  }

}