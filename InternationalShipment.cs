using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment6
{
    public class InternationalShipment : Shipment
    {
        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee
            ) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        private string destinationCountry ;

        public string DestinationCountry 
        {
            get { return destinationCountry; }
            set
            { 

                destinationCountry = string.IsNullOrWhiteSpace(value) ? "Invalid" : value; ;
            }
        }

        private decimal customsFee;
        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                 customsFee =( value > 0) ? value : 0;
                
            }
        }

        // Override EstimatedCost property
        public override decimal EstimatedCost
        {
            get { return (DeliveryFee + (Weight * 5) + customsFee); }
        }


    }
}
