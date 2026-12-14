using System;

namespace ConsoleApp1;

public class ExpressShipment : Shipment, ITrackable, IInsurable
{
    public double ExtraFee
    {
        get;
        set
        {
            if (value >= 0)
                field = value;

        }

    }
    public override double EstimatedCost
    {
        get { return deliveryFee + (weight * 5) + ExtraFee; }
    }

    public ExpressShipment(string trackingCode,
        string description,
        double weight,
        double deliveryFee,
        DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
    {

    }

    public override void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight}");
        Console.WriteLine($"DeliveryFee: {DeliveryFee}");
        Console.WriteLine($"EstimatedCost: {EstimatedCost}");
        Console.WriteLine($"Extra Fee:{ExtraFee}");


    }

    public string getTrackingStatus()
    {
        return $"Shipment {trackingCode} is Out for Delivery";
    }

    public double CalculateInsurance()
    {
        return EstimatedCost - 8/100 * EstimatedCost;
    }
}