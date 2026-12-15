using System;

namespace OOP_Session02.Smart_Delivery_Management_System
{
    internal class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
                else
                    throw new ArgumentException("Destination country cannot be empty.");
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
                else
                    throw new ArgumentException("Customs fee must be greater than or equal to zero.");
            }
        }

        public override decimal EstimatedCost()
        {
            return DeliveryFee + (Weight * 5m) + CustomsFee;
        }

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report - Tracking: {TrackingCode} | Country: {DestinationCountry} | Customs Fee: {CustomsFee} EGP");
        }

        public override void printShipmentDetails()
        {
            Console.WriteLine("International Shipment");
            base.printShipmentDetails();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
        }
    }
}