using OOP_Session02.Smart_Delivery_Management_System;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03.Smart_Delivery_Management_System
{
    internal class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment != null)
                shipment.printShipmentDetails();
        }
    }
}
