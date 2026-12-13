using oop_assignament_2;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop_assignament_2
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments;
        private int shipmentCount;
        public DeliveryCenter()
        {
            shipments = new Shipment[20];
            shipmentCount = 0;
        }
        public string CenterName
        {
            get; set;
        }
        public bool addShipment(Shipment shipment)
        {
            if (shipmentCount < shipments.Length)
            {
                shipments[shipmentCount] = shipment;
                shipmentCount++;
                return true;
            }
            else
            {
                return false;
            }

        }
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipmentCount)
                {
                    return shipments[index];
                }
                return default;
            }
            set
            {
                if (index >= 0 && index < shipmentCount)
                {
                    shipments[index] = value;
                }
            }
        }
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipmentCount; i++)
                {
                    if (shipments[i].trackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }
                return default;
            }
        }
        public void PrintAllShipments()
        {
            Console.WriteLine($"Delivery Center: {CenterName}");
            Console.WriteLine("All Shipments:");
            for (int i = 0; i < shipmentCount; i++)
            {
                Console.WriteLine($"Tracking Code: {shipments[i].trackingCode}, Description: {shipments[i].description}, Weight: {shipments[i].weight}, Delivery Fee: {shipments[i].deliveryFee}, Estimated Cost: {shipments[i].EstimatedCost}");
            }


        }
    }
}
