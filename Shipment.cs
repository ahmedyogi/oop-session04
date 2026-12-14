using System;

namespace ConsoleApp1;

public abstract class Shipment
{
    #region props
    protected string trackingCode;
    protected string description;
    protected double weight;
    protected double deliveryFee;

    public DeliveryAddress Destination { get; set; }

    public string TrackingCode
    {
        get { return field; }
        private set { if (!string.IsNullOrWhiteSpace(value)) field = value; }
    }

    public string Description
    {
        get { return field; }
        set { if (!string.IsNullOrWhiteSpace(value)) field = value; }
    }

    public double Weight
    {
        get { return field; }
        set { if (value > 0) field = value; }
    }

    public double DeliveryFee
    {
        get { return deliveryFee; }
        private set { if (value > 0) deliveryFee = value; }
    }

    #endregion


    #region constructors

    public Shipment(string trackingCode)
    {
        this.trackingCode = default;
        description = default;
        weight = default;
        deliveryFee = default;
        Destination = default;

        TrackingCode = trackingCode;
    }

    public Shipment(string trackingCode, string description, double weight, double deliveryFee, DeliveryAddress destination) : this(trackingCode)
    {
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
    }


    #endregion


    #region methods

    public abstract double EstimatedCost {get;}
    public void UpdateDeliveryFee(double newFee)
    {
        DeliveryFee = newFee;
    }

    public abstract void PrintShipment();

    public void updateWeight(double newWeight)
    {
        weight = newWeight;
    }

    public void updateWeight(double newWeight, double extraPackage)
    {
        this.weight += newWeight + extraPackage;
    }


    #endregion

}
