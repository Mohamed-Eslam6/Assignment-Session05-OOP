using Assignment_Session_05_OOP.From_Previous_Assignment;
using Assignment_Session_05_OOP.Helpers;
using Assignment_Session_05_OOP.Interfaces;
using Assignment_Session_05_OOP.Relations;
using Assignment_Session_05_OOP.Shipment_Types;

namespace Assignment_Session_05_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions

            #region Q1

            // a) The variable gets a copy of the reference, so both variables point to the same object
            // b) No. No new object is created, so a change through one variable shows through the other
            // c) Copying an object creates a new object with the same data
            //    Copying its reference only creates another variable pointing to the same object

            #endregion

            #region Q2

            // a) Shallow Copy: Creates a new object and copies its fields 
            // b) Deep Copy: creates a new object and also new copies of the objects it references
            // c) Shallow: only the reference is copied, so the original and the copy share the same object
            // d) Deep: each reference-type member gets its own new object, so nothing is shared
            // e) Editing the DeliveryAddress of a copied shipment: Deep Copy keeps the original shipment's address unchanged

            #endregion

            #region Q3

            // a) Static field belongs to the class and has one shared copy for all objects
            //    An instance field has a separate copy in each object
            // b) Static method belongs to the class and is called by the class name
            // c) Static constructor initializes static data. It has no parameters or access modifier,
            //    can't be called manually, and runs automatically once before the first use of the class
            // d) Static class contains only static members and can't be inherited
            //    No, you can't create an object from it

            #endregion

            #region Q4

            // a) A static method that adds a method to an existing type without modifying or inheriting it
            //    It is called like an instance method
            // b) this
            // c) Inside a non-generic, non-nested static class
            // d) No, It can only access public members

            #endregion

            #region Q5

            // a) A class split across several files using "partial", the compiler merges them into one class
            // b) To organize big classes, allow teamwork on separate files, and separate generated code from hand-written code
            // c) A method declared in one part of a partial class and optionally implemented in another part
            // d) Nothing breaks: the compiler removes the declaration and all its calls, with no error and no runtime cost

            #endregion

            #endregion

            #region Practical Questions

            DeliveryUtilities.PrintSystemTitle();
            Console.WriteLine();

            _ = Shipment.TotalShipmentsCreated;
            Console.WriteLine();

            #region Creating Shipments

            DeliveryUtilities.PrintSystemTitle("Creating Shipments...");
            Console.WriteLine();

            StandardShipment standardShipment = new StandardShipment(
                "SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir", 10));
            Console.WriteLine("Standard Shipment Created");

            ExpressShipment expressShipment = new ExpressShipment(
                "SH002", "Phone", 2, 60, new DeliveryAddress("Giza", "Dukki", 5), 30);
            Console.WriteLine("Express Shipment Created");

            InternationalShipment internationalShipment = new InternationalShipment(
                "SH003", "Airpods", 8, 120, new DeliveryAddress("Berlin", "St", 7), "Germany", 100);
            Console.WriteLine("International Shipment Created");

            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            #endregion

            #region Object Copying (Reference Assignment)

            DeliveryUtilities.PrintSystemTitle("Object Copying");
            Console.WriteLine();

            Shipment shipment1 = standardShipment;
            Shipment shipment2 = shipment1;      // copies the reference only

            Console.WriteLine($"Original Shipment  : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment  : {shipment2.TrackingCode}");
            Console.WriteLine();
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, shipment2)}");

            Shipment realCopy = shipment1.CopyShipment();
            Console.WriteLine();

            #endregion

            #region Shallow Copy

            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine("Shallow Copy");
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine();

            Shipment shallow = standardShipment.ShallowCopy();

            Console.WriteLine($"Original Shipment Address : {standardShipment.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}");
            Console.WriteLine();

            Console.WriteLine("Changing copied shipment address...");
            shallow.Destination.City = "Giza";
            Console.WriteLine();

            Console.WriteLine($"Original Shipment Address : {standardShipment.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standardShipment.Destination, shallow.Destination)}");
            Console.WriteLine();

            standardShipment.Destination.City = "Cairo";

            #endregion

            #region Deep Copy

            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine("Deep Copy");
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine();

            Shipment deep = standardShipment.DeepCopy();

            Console.WriteLine($"Original Shipment Address : {standardShipment.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}");
            Console.WriteLine();

            Console.WriteLine("Changing copied shipment address...");
            deep.Destination.City = "Giza";
            Console.WriteLine();

            Console.WriteLine($"Original Shipment Address : {standardShipment.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standardShipment.Destination, deep.Destination)}");
            Console.WriteLine();

            #endregion

            #region Extension Methods

            DeliveryUtilities.PrintSystemTitle("Extension Methods");
            Console.WriteLine();

            Console.WriteLine(standardShipment.GetSummary());
            Console.WriteLine(expressShipment.GetSummary());
            Console.WriteLine(internationalShipment.GetSummary());
            Console.WriteLine();

            Console.WriteLine($"{standardShipment.TrackingCode} Is Delivered : {standardShipment.IsDelivered()}");
            Console.WriteLine($"{internationalShipment.TrackingCode} Is Delivered : {internationalShipment.IsDelivered()}");
            Console.WriteLine();

            #endregion

            #region Tracking Status

            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            Console.WriteLine();

            standardShipment.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine();

            #endregion

            #region Static Utilities

            DeliveryUtilities.PrintSystemTitle("Static Utilities");
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Delivery Center", '-');
            Console.WriteLine();

            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            #endregion

            #region Partial Method

            DeliveryUtilities.PrintSystemTitle("Partial Method");
            Console.WriteLine();

            standardShipment.UpdateTrackingStatus("Delivered");
            Console.WriteLine($"{standardShipment.TrackingCode} Is Delivered : {standardShipment.IsDelivered()}");
            Console.WriteLine();

            #endregion

            #endregion

        }
    }
}
