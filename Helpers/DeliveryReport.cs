using Assignment_Session_05_OOP.Interfaces;
using Assignment_Session_05_OOP.Shipment_Types;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05_OOP.Helpers
{
    internal class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public void PrintInsurance(IInsurable shipment)
        {
            string name;

            if (shipment is StandardShipment)
                name = "Standard Shipment";
            else if (shipment is ExpressShipment)
                name = "Express Shipment";
            else if (shipment is InternationalShipment)
                name = "International Shipment";
            else
                name = "Shipment";

            Console.WriteLine($"{name} Insurance : {shipment.CalculateInsurance()} EGP");
        }
    }
}
