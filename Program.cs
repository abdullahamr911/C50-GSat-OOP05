using System.ComponentModel.Design;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

namespace C50_GSat_OOP05
{
    internal partial class Program
    {
        public class DeliveryAddress
        {
            public string city;
            public string street;
            public int BuildingNumber;

            public DeliveryAddress(string city, string street, int buildingNumber)
            {
                this.city = city;
                this.street = street;
                this.BuildingNumber = buildingNumber;
            }

            public string GetFullAddress()
            {
                return $"{BuildingNumber}, {street}, {city}";
            }
        }
       
        public class StandardShipment : Shipment
        {
            public StandardShipment(string trackingCode, string description,
                decimal weight, decimal deliveryFee, DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
            }

            public override decimal EstimatedCost
            {
                get { return Weight * 10 + DeliveryFee; }
            }

            public override void PrintShipment()
            {
                Console.WriteLine($"Tracking Code: {TrackingCode}");
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"Weight: {Weight}");
                Console.WriteLine($"Delivery Fee: {DeliveryFee}");
                Console.WriteLine($"Address: {Destination.GetFullAddress()}");
            }
   
        }

        static void Main(string[] args)
        {
            #region question 1
            //a) What happens when you assign one object variable to another object variable?
            //both variables refer to the same object and any change in one object  will affect on the other

            //b) Does assigning one object to another create a new object? Explain.
            //no it only takes a copy from the object and change on it's reference

            //c) What is the difference between copying an object and copying its reference ?
            //copying an object creates a new object with same data but copying an reference coppies a reference to the object so both variables points on the same object
            #endregion

            #region question 2
            //a) What is a Shallow Copy ?
            //it copies the object that creates a new object but coppies the reference of nested objects

            //b) What is a Deep Copy ?
            //it creats a complete copy of an object also if it's a nested object

            //c) What happens to reference-type members when a Shallow Copy is created?
            //it copies the object reference not the value

            //d) What happens to reference-type members when a Deep Copy is created?
            //it copies a new independent object to not change in the original object

            //e) Give one situation where Deep Copy would be safer than Shallow Copy.
            //if i want to change in the object without changing in the original object values
            #endregion

            #region question 3 
            //a) What is a static field, and how is it different from an instance field ?
            //it is a classed that is shared by all objects

            //b) What is a static method? Can a static method directly access instance members?
            //it belongs to class and it can be called without creating an object

            //c) What is a static constructor, and when is it executed ?
            //it is used to initialize static members 

            //d) What is a static class? Can you create an object from a static class?
            //it is a class that contais only static members and cannot create an object from ther class
            #endregion

            #region question 4
            //a) What is an Extension Method?
            //it is an method that allows me to add a method to an existed class

            //b) What keyword must be used in the first parameter of an extension method?
            //the keyword "this"

            //c) Where must an extension method be declared?
            //inside a static class

            //d) Can an extension method access private members of the class it extends?
            //no it cant
            #endregion

            #region question 5
            //a) What is a Partial Class?
            //a class that is devided into multiple files and combined in compilation

            //b) Why would a developer split one class into multiple files?
            //due to organziation and to write a clean code

            //c) What is a Partial Method?
            //it is a method declared in one part of a partial class and optionally implemented in another part

            //d) What happens if a declared partial method has no implementation?
            //it's declaration is removed during compilation
            #endregion


            DeliveryAddress address = new DeliveryAddress("Cairo", "Nasr City", 15);

            StandardShipment standard = new StandardShipment(
                "SH001", "Books", 5, 20, address);

            // Create more shipments
            StandardShipment standard2 = new StandardShipment(
                "SH002", "Laptop", 3, 30, address);

            StandardShipment standard3 = new StandardShipment(
                "SH003", "Clothes", 4, 40, address);

            Shipment shipment1 = standard;
            Shipment shipment2 = shipment1;
            Shipment shipment3 = shipment1.CopyShipment();

            shipment2.UpdateDeliveryFee(100);

            Console.Write("Shipment 1: ");
            shipment1.PrintShipment();
            Console.WriteLine("----------------------");


            Console.Write("Shipment 2: ");
            shipment2.PrintShipment();
            Console.WriteLine("----------------------");

            Console.Write("Shipment 3: ");
            shipment3.PrintShipment();

            Console.WriteLine("----------------------");

            Console.WriteLine("shallow copy");
            Shipment shipment4 = shipment1.shallowCopy();

            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.city}");
            Console.WriteLine($"Copied Shipment Address : {shipment4.Destination.city}");

            Console.WriteLine("Changing copied shipment address...");

            shipment4.Destination.city = "Giza";

            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.city}");
            Console.WriteLine($"Copied Shipment Address : {shipment4.Destination.city}");

            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, shipment4.Destination)}");


            Shipment shipment5 = shipment1.DeepCopy();
            Console.WriteLine("----------------------");
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.city}");
            Console.WriteLine($"Copied Shipment Address : {shipment5.Destination.city}");

            Console.WriteLine("Changing copied shipment address...");

            shipment5.Destination.city = "Giza";

            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.city}");
            Console.WriteLine($"Copied Shipment Address : {shipment5.Destination.city}");

            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, shipment5.Destination)}");

            Console.WriteLine("----------------------");
            Console.WriteLine($"Total Shipments Created : {Shipment.TotalShipmentCreated}");
            Console.WriteLine("==========================================");
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");


            Console.WriteLine(standard.GetSummary());

            Console.WriteLine(standard.IsDelivered());

            standard.TrackingStatus = "Delivered";

            Console.WriteLine(standard.IsDelivered());

            standard.UpdateTrackingStatus("Out For Delivery");
        }
    }
}
