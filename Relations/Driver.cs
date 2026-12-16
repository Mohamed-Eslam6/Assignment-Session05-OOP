using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05_OOP.Relations
{
    public class Driver
    {
        private string? fullName ;
        private string? phoneNumber ;

        public int DriverId { get; private set; }

        public string? FullName
        {
            get => fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("FullName Must be Not null or White Space");
                    
                fullName = value;
            }
        }

        public string? PhoneNumber
        {
            get => phoneNumber;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Phone Number Must be Not null or White Space");
                phoneNumber = value;
            }
        }

        public Driver(int driverId, string? fullName, string? phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    
    }
}
