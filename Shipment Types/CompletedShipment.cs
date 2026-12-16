using Assignment_Session_05_OOP.From_Previous_Assignment;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05_OOP.Shipment_Types
{
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination)
            : base(trackingcode, description, weight, deliveryfee, destination)
        {
        }
        public override decimal EstimatedCost => DeliveryFee + (5 * Weight);

        public override void PrintShipment()
        {
            Console.WriteLine("---------------------- Completed Shipment -------------------");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine("================================================");
        }
    }
}
