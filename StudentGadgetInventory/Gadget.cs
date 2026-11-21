public class Gadget
{
    // Public fields
    public string brand;
    public string model;
    public int batteryLevel;

    // Parameterized constructor
    public Gadget(string gadgetBrand, string gadgetModel, int initialBattery)
    {
        brand = gadgetBrand;
        model = gadgetModel;
        batteryLevel = initialBattery;
    }

    // Default constructor (bonus)
    public Gadget()
    {
        brand = "Generic";
        model = "Prototype";
        batteryLevel = 100;
    }

    // Methods
    public void DisplaySpecs()
    {
        Console.WriteLine($"Device: {brand} {model} | Battery: {batteryLevel}%");
    }

    public void UseGadget()
    {
        Console.WriteLine($"{brand} {model} is now active and running an app!");
    }
}