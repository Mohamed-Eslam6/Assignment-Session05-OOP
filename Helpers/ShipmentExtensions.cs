using Assignment_Session_05_OOP.From_Previous_Assignment;
using Assignment_Session_05_OOP.Shipment_Types;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05_OOP.Helpers
{
    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            string type = shipment switch
            {
                StandardShipment => "Standard",
                ExpressShipment => "Express",
                PriorityInternationalShipment => "Priority International",
                InternationalShipment => "International",
                CompletedShipment => "Completed",
                _ => "Unknown"
            };

            return $"{shipment.TrackingCode} | {type} | {shipment.Weight} KG | {shipment.TrackingStatus}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return shipment.TrackingStatus == "Delivered";
        }
    }
}
