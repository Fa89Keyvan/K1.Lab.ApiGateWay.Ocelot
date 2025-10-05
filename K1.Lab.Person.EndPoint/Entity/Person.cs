namespace K1.Lab.PersonApi.EndPoint.Entity;

public sealed class Person
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private Person()
    {
        
    }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public Person(string firstName, string lastName)
    {
        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
    }

    public Guid Id { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }

    internal void ChangeFirstName(string firstName)
    {
        FirstName = firstName;
    }
    internal void ChangeLastName(string lastName)
    {
        LastName = lastName;
    }
}
