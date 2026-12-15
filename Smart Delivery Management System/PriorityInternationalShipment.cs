using OOP_Session02.Smart_Delivery_Management_System;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03.Smart_Delivery_Management_System
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight,
        decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"[Priority Customs Report] Tracking: {TrackingCode} | Country: {DestinationCountry} | Customs: {CustomsFee} EGP");
        }
    }
}
