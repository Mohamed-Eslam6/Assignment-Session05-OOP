using Assignment_Session_05_OOP.Interfaces;
using Assignment_Session_05_OOP.Relations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05_OOP.From_Previous_Assignment
{
    public class DelivaryCenter
    {
        private Shipment[] shipments;
        private string? centerName;
        public string? CenterName { get; set; }
        public Driver? Driver { get; set; }
        public DelivaryCenter()
        {
            shipments = new Shipment[20];
        }

        // Integer Idexer
        public Shipment this[int index]
        {
            get
            {
                if (shipments is null || index < 0 || index >= shipments.Length)
                {
                    return default!;
                }
                return shipments[index];
            }
            set
            {
                if (shipments is null || index < 0 || index >= shipments.Length)
                {
                    return;
                }
                shipments[index] = value;
            }

        }

        // String Indexer
        public Shipment this[string trackingcode]
        {
            get
            {
                if (shipments is null || string.IsNullOrWhiteSpace(trackingcode)) 
                    return default!;

                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && trackingcode == shipments[i].TrackingCode) return shipments[i];
                }
                return default!;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipments is null)
            {
                shipments = new Shipment[20];
            }

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] is null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingcode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingcode)
                {
                    for (int j = i + 1; j < shipments.Length; j++)
                    {
                        shipments[j - 1] = shipments[j];
                    }
                    shipments[shipments.Length - 1] = null!;  // افضى اخر خانه 
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            if (Driver != null)
                Console.WriteLine($"Driver : {Driver.FullName}\n");
            else
                Console.WriteLine("Unknown Driver");

            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                    shipment.PrintShipment();      
            }

            Console.WriteLine();
        }
        public void PrintTrackingStatuses()
        {
            Console.WriteLine("---------------------- Tracking ------------------------");

            foreach (Shipment shipment in shipments)
            {
                if (shipment is ITrackable trackable)
                {
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }
    }
}
