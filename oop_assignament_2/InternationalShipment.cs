using System;
using System.Collections.Generic;
using System.Text;

namespace oop_assignament_2
{
    internal class InternationalShipment : Shipment
    {
        //feilds
        private string DestinationCountry;
        private decimal CustomsFee;
        //properties
        public string destinationCountry
        {
            get { return DestinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && value.Length > 2)
                {
                    DestinationCountry = value;
                }
                else
                {
                    throw new ArgumentException("Destination country must be at least 3 characters long.");
                }
            }
        }
        public decimal customsFee
        {
            get { return CustomsFee; }
            set
            {
                if (value >= 0)
                {
                    CustomsFee = value;
                }
                else
                {
                    throw new ArgumentException("Customs fee must be greater than or equal to zero.");
                }
            }
        }
        public override decimal EstimatedCost
        {
            get { return base.deliveryFee + (weight * 5) + customsFee; }
        }
        // Constructor
        public InternationalShipment(string trackingCode, string description,decimal weight,decimal deliveryFee,DeliveryAddress destination,string destinationCountry,
          decimal customsFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            this.destinationCountry = destinationCountry;
            this.customsFee = customsFee;

        }

      
        
    }
}
