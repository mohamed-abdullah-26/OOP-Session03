using OOP_Session02.Smart_Delivery_Management_System;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03.Smart_Delivery_Management_System
{
    internal class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight,
        decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
    }
}
