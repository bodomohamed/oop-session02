using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment6
{
    public class StandardShipment : Shipment 
    {
        
            public StandardShipment(string trackingCode) : base(trackingCode)
            {
                Description = "Unknown";
                Weight = 1;
                UpdateDeliveryFee(50);
                Destination = default;
            }
        

    }



}
