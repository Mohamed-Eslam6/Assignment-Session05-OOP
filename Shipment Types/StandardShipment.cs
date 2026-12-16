using Assignment_Session_05_OOP.From_Previous_Assignment;
using Assignment_Session_05_OOP.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05_OOP.Shipment_Types
{
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination)
            : base(trackingcode, description, weight, deliveryfee, destination)
        {

        }
        public override decimal EstimatedCost => DeliveryFee + (5 * Weight);
        public override void PrintShipment()
        {
            Console.WriteLine("---------------------- Standard Shipment -------------------");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine();
        }
        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }
}
