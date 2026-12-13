using System;
using System.Collections.Generic;
using System.Text;

namespace oop_assignament_2
{
    internal class Shipment
    {
       //fields

       private string TrackingCode;
        private string Description;
        private  decimal Weight;
        private decimal DeliveryFee;
        private DeliveryAddress Destination;

        // properties
        public string trackingCode
        {
            get { return TrackingCode; }
           private set 
            { 
              if(!string.IsNullOrWhiteSpace(value))
                {
                    TrackingCode = value;
                }
            }
        }
        public string description
        {
            get { return Description; }
            set 
            {
              if(!string.IsNullOrWhiteSpace(value))
                {
                    Description = value;
                }
            }
        }
        public decimal weight
        {
            get { return Weight; }
            set
            {
                if (value > 0)
                {
                    Weight = value;
                }
                else
                {
                    throw new ArgumentException("Weight must be greater than zero.");
                }
            }
        }


        public decimal deliveryFee
        {
            get { return DeliveryFee; }
            private set
            {
               if(value >= 50)
                {
                    DeliveryFee = value;
                }
                else
                {
                    throw new ArgumentException("Delivery fee must be more than 50.");
                }
            }
        }
        public DeliveryAddress destination
        {
            get { return Destination; }
            set { Destination = value; }
        }
        public virtual decimal EstimatedCost
        {
          get { return deliveryFee + (weight * 5); }
        }
        
        //constructors "overloading"
        //first CTOR.
        public Shipment(string trackingCode):this(trackingCode, "No description", 1, 50, new DeliveryAddress("Unknown", "Unknown",5))
        {
           
        }
        //second CTOR.
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            //tracking code validation
            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                this.trackingCode = trackingCode;
            }
            else {throw new ArgumentException("Invalid tracking code.");}
            //description validation
            if(!string.IsNullOrWhiteSpace(description))
            {
                this.description = description;
            }
            else { this.description = "Unknown"; }
            //weight validation
            if (weight <= 0)
            {
                throw new ArgumentException("Weight must be greater than zero.");
            }
            else {this.weight = weight;}
            //delivery fee validation
            if (deliveryFee < 50)
            {
                throw new ArgumentException("Delivery fee must be equal to or more than 50.");
            }
            else { this.deliveryFee = deliveryFee; }
            //destination validation
            if(string.IsNullOrWhiteSpace(destination.city)||string.IsNullOrWhiteSpace(destination.street)||destination.buildingNumber <= 0)
            {
                throw new ArgumentException("Invalid destination.");
            }
            else { this.destination = destination; }

        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee >= 50)
            {
                deliveryFee = newFee;
            }
            else
            {
                throw new ArgumentException("Delivery fee must be equal to or more than 50.");
            }
        }
        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {trackingCode}");
            Console.WriteLine($"Description: {description}");
            Console.WriteLine($"Weight: {weight} kg");
            Console.WriteLine($"Delivery Fee: {deliveryFee:C}");
            Console.WriteLine($"Destination: {destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:C}");
        }

    }
}
