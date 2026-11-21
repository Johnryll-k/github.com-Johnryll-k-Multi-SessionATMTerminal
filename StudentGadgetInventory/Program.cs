class Program
{
    static void Main(string[] args)
    {
        // Create two objects using the parameterized constructor
        Gadget laptop1 = new Gadget("Acer", "Aspire Lite 15", 85);
        Gadget phone1 = new Gadget("Apple", "iPhone 14 Pro", 92);

        // Call methods on laptop1
        laptop1.DisplaySpecs();
        laptop1.UseGadget();

        // Update phone1 battery level directly
        phone1.batteryLevel = 60;

        // Call methods on phone1
        phone1.DisplaySpecs();
        phone1.UseGadget();

        // Bonus: Create object with default constructor
        Gadget testDevice = new Gadget();
        testDevice.DisplaySpecs();
    }
}