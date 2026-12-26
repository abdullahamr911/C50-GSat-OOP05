
namespace C50_GSat_OOP05
{
    internal partial class Program
    {
        public abstract partial class Shipment
        {
            private string trackingCode;
            private string description;
            private decimal weight;
            private decimal deliveryFee;

            public static int TotalShipmentCreated = 0;

            static Shipment()
            {
                TotalShipmentCreated = 0;
                Console.WriteLine("Shipment System Initialized");
            }

            public static int GetTotalShipmentsCreated()
            {
                return TotalShipmentCreated;
            }

            public DeliveryAddress Destination { get; set; }

            public string TrackingCode
            {
                get { return trackingCode; }
                set { trackingCode = value; }
            }

            public string Description
            {
                get { return description; }
                set { description = value; }
            }

            public decimal Weight
            {
                get { return weight; }
                set { weight = value; }
            }

            public decimal DeliveryFee
            {
                get { return deliveryFee; }
                set { deliveryFee = value; }
            }

            public abstract decimal EstimatedCost { get; }

            public Shipment(string trackingCode, string description,
                decimal weight, decimal deliveryFee, DeliveryAddress destination)
            {
                this.trackingCode = trackingCode;
                this.description = description;
                this.weight = weight;
                this.deliveryFee = deliveryFee;
                this.Destination = destination;

                TotalShipmentCreated++;
            }

            public Shipment CopyShipment()
            {
                return (Shipment)MemberwiseClone();
            }

            public Shipment shallowCopy()
            {
                return (Shipment)MemberwiseClone();
            }

            public Shipment DeepCopy()
            {
                Shipment copy = (Shipment)MemberwiseClone();

                copy.Destination = new DeliveryAddress(
                    Destination.city,
                    Destination.street,
                    Destination.BuildingNumber
                );

                return copy;
            }

            public void UpdateDeliveryFee(decimal newFee)
            {
                deliveryFee = newFee;
            }

            public abstract void PrintShipment();

            public void UpdateWeight(decimal newWeight)
            {
                weight = newWeight;
            }

            public void UpdateWeight(double newWeight)
            {
                weight = (decimal)newWeight;
            }
            
            partial void OnTrackingStatusChanged(string newStatus)
            {
                Console.WriteLine($"Tracking status changed to: {newStatus}");
            }
        }
    }
}
