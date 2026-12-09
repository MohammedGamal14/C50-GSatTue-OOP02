using System;
using System.Collections.Generic;
using System.Text;

namespace oop2
{
    public class StandardShipment : Shipment
    {
        protected override string ShipmentTypeName
        {
            get { return "Standard Shipment"; }
        }

        public StandardShipment(string trackingCode, string description, decimal weight,
                                decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
    }
}