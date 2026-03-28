namespace APBD_EquipmentRental.Domain.Equipment;

public enum ProjectorLightSource
{
    Lamp,
    LED,
    Laser
}

public class Projector : Device
{
    public string Resolution {get; set;}
    public int BrightnessInLumens {get; set;}
    public ProjectorLightSource LightSource {get; set;}
    
    public Projector(string name, string model, decimal price, 
        string resolution, int brightness, ProjectorLightSource lightSource) 
        : base( name, model, price)
    {
        Resolution = resolution;
        BrightnessInLumens = brightness;
        LightSource = lightSource; 
    }
    
    protected override string GetSpecificDetails() => 
        $"Rozdzielczość: {Resolution}, Jasność: {BrightnessInLumens}lm, Źródło: {LightSource}";
}