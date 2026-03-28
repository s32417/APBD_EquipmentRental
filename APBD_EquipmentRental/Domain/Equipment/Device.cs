namespace APBD_EquipmentRental.Domain.Equipment;

public enum EquipmentStatus
{
    Available,
    Rented,
    InMaintenance
}

public abstract class Device
{
    public Guid Id {get; protected set;} 
    public string Name {get; set;}
    public string Model {get; set;}
    public decimal Price {get; set;}
    
    public EquipmentStatus Status {get; set;}
    
    protected Device(string name, string model, decimal price)
    {
        Id = Guid.NewGuid();
        Name = name;
        Model = model;
        Price = price;
        Status = EquipmentStatus.Available;
    }
    
    protected abstract string GetSpecificDetails();
            
    public override string ToString()
    {
        return $"[{Status}] {GetType().Name}: {Name} {Model} ({Price:C}) | {GetSpecificDetails()}";
    }
}