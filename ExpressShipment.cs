using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment6
{
    public class ExpressShipment : Shipment
    {
        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination, decimal extraFees) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFees = extraFees;
        }

        private decimal extraFees ;

        public decimal ExtraFees
        {
            get { return extraFees; }
            set 
            {
                extraFees = (value > 0) ? value : 0;
            }
        }

        // Override EstimatedCost property
        public override decimal EstimatedCost
        {
            get { return (DeliveryFee + (Weight * 5) + extraFees); }
        }

    }
}
