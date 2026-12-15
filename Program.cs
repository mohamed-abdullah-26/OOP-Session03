using OOP_Session02.Smart_Delivery_Management_System;
using OOP_Session03.Smart_Delivery_Management_System;

namespace OOP_Session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Smart Delivery Management System

            Driver driver = new Driver(101, "Ahmed Mohamed", "01012345678");

            DeliveryCenter center = new DeliveryCenter("Cairo Central Hub");
            center.Driver = driver;

            DeliveryAddress standardAddress = new DeliveryAddress("Cairo", "Nasr City", 15);
            StandardShipment standardShipment = new StandardShipment(
                "SH001", "Laptop", 3m, 80m, standardAddress);

            DeliveryAddress expressAddress = new DeliveryAddress("Giza", "Dokki", 22);
            ExpressShipment expressShipment = new ExpressShipment(
                "SH002", "Mobile Phone", 2m, 60m, expressAddress, 30m);

            DeliveryAddress intlAddress = new DeliveryAddress("Berlin", "Mitte", 10);
            InternationalShipment internationalShipment = new InternationalShipment(
                "SH003", "Television", 8m, 120m, intlAddress, "Germany", 100m);

            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);

            center.PrintAllShipments();

            Console.WriteLine("Printing Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(standardShipment);
            DeliveryHelper.PrintShipmentDetails(expressShipment);
            DeliveryHelper.PrintShipmentDetails(internationalShipment);

            Console.WriteLine("Updating Weight...");
            Console.WriteLine($"Original Weight: {standardShipment.Weight} KG");

            standardShipment.UpdateWeight(5m);
            Console.WriteLine($"Updated Weight: {standardShipment.Weight} KG");

            standardShipment.UpdateWeight(5m, 0.5m);
            Console.WriteLine($"Updated Weight After Packing: {standardShipment.Weight} KG");

            Console.WriteLine("Printing Using Shipment[]...");
            Shipment[] mixedShipments = new Shipment[]
            {
                standardShipment,
                expressShipment,
                internationalShipment
            };

            foreach (Shipment shipment in mixedShipments)
            {
                shipment.printShipmentDetails();
                Console.WriteLine("------------------------------------------");
            }

            DeliveryAddress priorityAddress = new DeliveryAddress("Munich", "Schwabing", 8);
            PriorityInternationalShipment priorityShipment = new PriorityInternationalShipment(
                "SH004", "Medical Device", 4m, 150m, priorityAddress, "Germany", 120m);
            priorityShipment.GenerateCustomsReport();

            CompletedShipment completedShipment = new CompletedShipment(
                "SH005", "Books", 1.5m, 50m, standardAddress);
            completedShipment.printShipmentDetails();


            #endregion
        }
    }
}
