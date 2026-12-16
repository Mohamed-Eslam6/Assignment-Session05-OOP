using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05_OOP.From_Previous_Assignment
{
    public abstract partial class Shipment
    {
        public string TrackingStatus { get; protected set; } = "In Transit";

        partial void OnTrackingStatusChanged(string newStatus);

        public virtual string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} status: {TrackingStatus}";
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus) || newStatus == TrackingStatus)
                return;

            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }
    }
}
