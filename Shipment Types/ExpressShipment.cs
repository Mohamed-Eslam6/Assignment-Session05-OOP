using Assignment_Session_05_OOP.From_Previous_Assignment;
using Assignment_Session_05_OOP.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05_OOP.Shipment_Types
{
    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get => extraFee;
            set
            {
                if (value < 0) 
                    throw new ArgumentException("Extra Fee must be >= 0");
                extraFee = value;
            }
        }

        public override decimal EstimatedCost => DeliveryFee + (5 * Weight) + ExtraFee;

        public ExpressShipment(string trackingcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination, decimal extrafee)
            : base(trackingcode, description, weight, deliveryfee, destination)
        {
            ExtraFee = extrafee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine("---------------------- Express Shipment -------------------");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine();

        }
        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }
}
