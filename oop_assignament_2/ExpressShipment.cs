using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace oop_assignament_2
{
    internal class ExpressShipment : Shipment
    {
        // fields
        private decimal ExtraFee;
        //properties
        public decimal extraFee
        {
            get { return ExtraFee; }
            set
            {
                if (value >= 0)
                {
                    ExtraFee = value;
                }
                else
                {
                    throw new ArgumentException("Extra fee must be greater than or equal to zero.");
                }
            }
        }
        public override decimal EstimatedCost
        {
            get { return base.deliveryFee + (weight * 5) + extraFee; }
        }
        // Constructor
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination,decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
          this.extraFee = extraFee;

        }   
    
    }
}
