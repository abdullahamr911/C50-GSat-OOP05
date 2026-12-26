namespace C50_GSat_OOP05
{
    internal partial class Program
    {
        public abstract partial class Shipment
        {
            public string TrackingStatus { get; set; } = "In Transit";

            partial void OnTrackingStatusChanged(string newStatus);


            public virtual string GetTrackingStatus()
            {
                return TrackingStatus;
            }

            public void UpdateTrackingStatus(string newStatus)
            {
                TrackingStatus = newStatus;

                OnTrackingStatusChanged(newStatus);
            }
        }
    }
}