using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05_OOP.From_Previous_Assignment
{
    public abstract partial class Shipment
    {
        public static int TotalShipmentsCreated;

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Intialized");
        }

        private string? trackingCode ;
        private string? description;
        private decimal weight;
        private decimal delivaryFee;
        public DeliveryAddress Destination { get; set; }
        public string? TrackingCode
        {
            get => trackingCode;
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }

            }
        }
        public string? Description
        {
            get => description;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }

            }
        }
        public decimal Weight
        {
            get => weight;
            set
            {
                if (value > 0) weight = value;

            }

        }
        public decimal DeliveryFee
        {
            get => delivaryFee;
            private set
            {
                if (value > 0) delivaryFee = value;

            }

        }
        public abstract decimal EstimatedCost { get; }

        public Shipment(string trackingCode) : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 1))
        {
        }
        public Shipment(string trackingcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingcode))
            {
                throw new ArgumentException("Tracking Code Can't be null or empty");
            }
            TrackingCode = trackingcode;
            Description = string.IsNullOrWhiteSpace(description) ? "Unknown" : description;
            Weight = weight > 0 ? weight : 1;
            DeliveryFee = deliveryfee > 0 ? deliveryfee : 50;
            Destination = destination;
            TotalShipmentsCreated ++;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;              
        }

        public abstract void PrintShipment();

        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;                       
        }

        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (packingWeight < 0) return;
            Weight = newWeight + packingWeight;
        }
        //////////////////////////////////////////////////////////////////////////////////////

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        public Shipment CopyShipment()
        {
            return ShallowCopy();
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            copy.Destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);
            return copy;
        }

        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }




    }
}
