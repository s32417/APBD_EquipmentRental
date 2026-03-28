namespace APBD_EquipmentRental.Domain.Equipment;

public class Laptop : Device
{
    public double ScreenSize {get; set;}
    public int RamSize {get; set;}
    public int StorageSize {get; set;}
    public bool IsForGaming {get; set;}
    
    public Laptop(string name, string model, decimal price, 
        double screenSize, int ramSize, int storageSize, bool isForGaming) 
        : base(name, model, price)
    {
        ScreenSize = screenSize;
        RamSize = ramSize;
        StorageSize = storageSize;
        IsForGaming = isForGaming;
    }
    
    protected override string GetSpecificDetails() => 
        $"Ekran: {ScreenSize}\", RAM: {RamSize}GB, Dysk: {StorageSize}GB, Gamingowy: {(IsForGaming ? "Tak" : "Nie")}";
}