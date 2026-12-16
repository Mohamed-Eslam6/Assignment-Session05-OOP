using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05_OOP.From_Previous_Assignment
{
    public class DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
        public string GetFullAddress()
        {
            return $"City:{City}, Street: {Street}, Building Number:{BuildingNumber}";
        }
    }
}
