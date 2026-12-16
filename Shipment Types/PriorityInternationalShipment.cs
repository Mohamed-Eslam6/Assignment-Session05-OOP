using Assignment_Session_05_OOP.From_Previous_Assignment;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05_OOP.Shipment_Types
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingcode, string description, decimal weight, decimal deliveryfee,
            DeliveryAddress destination, string destinationcountry, decimal customfee)
            : base(trackingcode, description, weight, deliveryfee, destination, destinationcountry, customfee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"Priority Customs Report for {TrackingCode} - {DestinationCountry}");
        }
    }
}
