namespace APBD_EquipmentRental.Domain.Users;

public class Student : User
{
    public string IndexNumber {get; set;}
    
    public override int MaxActiveRentals => 2;
            
    public Student(string firstName, string lastName, string email, string phoneNumber, string indexNumber) 
        : base(firstName, lastName, email, phoneNumber)
    {
        IndexNumber = indexNumber;
    }
}