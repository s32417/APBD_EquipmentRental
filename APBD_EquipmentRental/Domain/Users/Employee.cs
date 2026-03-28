namespace APBD_EquipmentRental.Domain.Users;

public class Employee : User
{
    public string Department {get; set;}
    public string Profession {get; set;}
    
    public override int MaxActiveRentals => 5;
            
    public Employee(string firstName, string lastName, string email, string phoneNumber, string department, string profession) 
        : base(firstName, lastName, email, phoneNumber)
    {
        Department = department;
        Profession = profession;
    }
}