using System;

namespace ConsoleApp1;

public class PriorityInternationalShipment : InternationalShipment, ITrackable
{
    public PriorityInternationalShipment(string DestinationCountry, double CustomFee, string trackingCode, string description, double weight, double deliveryFee, DeliveryAddress destination) : base(DestinationCountry, CustomFee, trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public sealed override void GenerateCustomsReport()
    {
        base.GenerateCustomsReport();
    }
    string ITrackable.getTrackingStatus()
    {
        return "";
    }
}
