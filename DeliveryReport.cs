using System;

namespace ConsoleApp1;

public class DeliveryReport
{
    public void PrintShipment(ITrackable shipment)
    {
        Console.WriteLine(shipment.getTrackingStatus());

    }

    public void PrintInsurance(IInsurable shipment)
    {
        Console.WriteLine(shipment.CalculateInsurance());
    }
}
