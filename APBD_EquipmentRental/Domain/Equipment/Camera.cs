namespace APBD_EquipmentRental.Domain.Equipment;

public class Camera : Device
{
    public bool HasLensIncluded {get; set;}
    public string VideoResolution {get; set;}

    public Camera(string name, string model, decimal price, bool hasLensIncluded, string videoResolution) : base(name, model, price)
    {
        HasLensIncluded = hasLensIncluded;
        VideoResolution = videoResolution;
    }

    protected override string GetSpecificDetails() => $"Obiektyw w zestawie: {(HasLensIncluded ? "Tak" : "Nie")}, Rozdzielczość: {VideoResolution}";
}