namespace Assignment6;

internal class Program
{
    static void Main(string[] args)
    {
        #region Part 01 : Theoretical Questions
        //Q01
        // A) The difference between a class and a struct is that a class is a reference type, while a struct is a value type
        //    This means that when you create an instance of a class, it is stored on the heap and accessed through a reference, while an instance of a struct is stored on the stack and accessed directly
        //    Classes can have inheritance and polymorphism, while structs cannot
        //    Classes can have destructors, while structs cannot
        //    Classes can have parameterless constructors, while structs cannot
        // B) Because we can inherit from a class, we can create a new class that has all the properties and methods of the base class, and we can also add new properties and methods to the derived class
        //    This allows us to create a hierarchy of classes that share common functionality, which can make our code more organized and easier to maintain in large applications

        //Q02
        // A) Shipment is the parent class
        // B) ExpressShipment is the child class
        // C) String trackingCode is inherited from the parent class Shipment
        // D) To make it more readable , use less space of the memory and avoid redundancy
        #endregion

        #region Part 02 : Practical
        //Smart Delivery Management System 

        // 1. Create DeliveryCenter
        DeliveryCenter center = new DeliveryCenter();

        // 2. Read Center Name
        Console.Write("Enter Center Name: ");
        center.CenterName = Console.ReadLine();

        // 3. Create StandardShipment
        Console.Write("Enter Tracking Code: ");
        string standardCode = Console.ReadLine();

        Console.Write("Enter Description: ");
        string standardDescription = Console.ReadLine();

        Console.Write("Enter Weight: ");
        decimal standardWeight = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Enter Delivery Address:");
        DeliveryAddress standardAddress =  ReadAddress();   // console.ReadLine(); dosen't work in this case so we need to create a method to read the address

        StandardShipment standard = new StandardShipment(standardCode);

        standard.Description = standardDescription;
        standard.Weight = standardWeight;
        standard.Destination = standardAddress;

        // 4. Create ExpressShipment
        Console.Write("Enter Tracking Code: ");
        string expressCode = Console.ReadLine();

        Console.Write("Enter Description: ");
        string expressDescription = Console.ReadLine();

        Console.Write("Enter Weight: ");
        decimal expressWeight = decimal.Parse(Console.ReadLine());

        Console.Write("Enter Delivery Fee: ");
        decimal expressFee = decimal.Parse(Console.ReadLine());

        Console.Write("Enter Extra Fees: ");
        decimal extraFees = decimal.Parse(Console.ReadLine());

        DeliveryAddress expressAddress = ReadAddress();

        ExpressShipment express = new ExpressShipment(
            expressCode,
            expressDescription,
            expressWeight,
            expressFee,
            expressAddress,
            extraFees
        );

        // 5. Create InternationalShipment
        Console.Write("Enter Tracking Code: ");
        string internationalCode = Console.ReadLine();

        Console.Write("Enter Description: ");
        string internationalDescription = Console.ReadLine();

        Console.Write("Enter Weight: ");
        decimal internationalWeight = decimal.Parse(Console.ReadLine());

        Console.Write("Enter Delivery Fee: ");
        decimal internationalFee = decimal.Parse(Console.ReadLine());

        Console.Write("Enter Destination Country: ");
        string country = Console.ReadLine();

        Console.Write("Enter Customs Fee: ");
        decimal customsFee = decimal.Parse(Console.ReadLine());

        DeliveryAddress internationalAddress = ReadAddress();

        InternationalShipment international =
            new InternationalShipment(
                internationalCode,
                internationalDescription,
                internationalWeight,
                internationalFee,
                internationalAddress,
                country,
                customsFee
            );

        // 7. Add Shipments to DeliveryCenter
        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);

        // 8. Print All Shipments
        Console.WriteLine(" All Shipments ");
        Console.WriteLine("Center Name: " + center.CenterName);

        center.PrintAllShipments();

        // 9. Search using String Indexer
        Console.WriteLine(" Search Shipment ");

        Console.Write("Enter Tracking Code to Search: ");
        string searchCode = Console.ReadLine();

        Shipment found = center[searchCode];

        if (found != null)
        {
            Console.WriteLine("\nShipment Found:");
            found.PrintShipment();
        }
        else
        {
            Console.WriteLine("Shipment Not Found!");
        }

        // 10. Remove Shipment
        Console.WriteLine(" Remove Shipment ");

        Console.Write("Enter Tracking Code to Remove: ");
        string removeCode = Console.ReadLine();

        bool removed = center.RemoveShipment(removeCode);

        if (removed)
            Console.WriteLine("Shipment Removed Successfully!");
        else
            Console.WriteLine("Shipment Not Found!");

        // 11. Print Remaining Shipments
        Console.WriteLine(" Remaining Shipments ");

        center.PrintAllShipments();

        Console.ReadKey(); // Wait for user input before closing the console window 


        // Read Delivery Address
        static DeliveryAddress ReadAddress()
        {
            Console.Write("Enter City: ");
            string city = Console.ReadLine();

            Console.Write("Enter Street: ");
            string street = Console.ReadLine();

            Console.Write("Enter Building Number: ");
            int buildingNumber = int.Parse(Console.ReadLine());

            return new DeliveryAddress(city, street, buildingNumber);
        }




        #endregion
    }
}
