using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP05
{
    internal static class ShipmentExtensions
    {
        public static string GetSummary(this Program.Shipment shipment)
        {
            string shipmentType = shipment.GetType().Name.Replace("Shipment", "");

            return $"{shipment.TrackingCode} | {shipmentType} | {shipment.Weight} KG | {shipment.GetTrackingStatus()}";
        }

        public static bool IsDelivered(this Program.Shipment shipment)
        {
            return shipment.GetTrackingStatus() == "Delivered";
        }
    }
}

