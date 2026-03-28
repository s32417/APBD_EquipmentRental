namespace APBD_EquipmentRental.Domain.Users;

public abstract class User
{
    public Guid Id {get; protected set;}
    public string FirstName {get; set;}
    public string LastName {get; set;}
    public string Email {get; set;} 
    public string PhoneNumber {get; set;}
    
    public abstract int MaxActiveRentals {get;}
    protected User(string firstName, string lastName, string email, string phoneNumber)
    {
        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
    }
    
    public string FullName => $"{FirstName} {LastName}";
    public override string ToString() => $"[{GetType().Name}] {FullName}";
}