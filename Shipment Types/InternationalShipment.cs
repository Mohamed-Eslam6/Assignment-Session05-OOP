using Assignment_Session_05_OOP.From_Previous_Assignment;
using Assignment_Session_05_OOP.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05_OOP.Shipment_Types
{
    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private decimal customFee;
        private string destinationCountry = default!;
        public string DestinationCountry
        {
            get => destinationCountry;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Destination Country Can't be Null or WhiteSpace");
                }
                destinationCountry = value;
            }
        }
        public decimal CustomsFee
        {
            get => customFee;
            set
            {
                if (value < 0) throw new ArgumentException("Custom Fee Must be >= Zero");
                customFee = value;
            }
        }
        public override decimal EstimatedCost => DeliveryFee + (5 * Weight) + CustomsFee;
        public InternationalShipment(string trackingcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination, string destinationcountury, decimal customfee)
            : base(trackingcode, description, weight, deliveryfee, destination)
        {
            DestinationCountry = destinationcountury;
            CustomsFee = customfee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine("---------------------- International Shipment -------------------");
            Console.WriteLine($"Tracking Code      : {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Estimated Cost     : {EstimatedCost} EGP");
            Console.WriteLine();

        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report for {TrackingCode} - {DestinationCountry} - Customs Fee: {CustomsFee}");
        }
        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
    }
}
