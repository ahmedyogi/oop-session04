using System;

namespace ConsoleApp1;

public class DeliveryCenter
{
    #region props
    public string CenterName
    {
        get;
        set;
    }
    public Driver Driver { get; set; }

    private Shipment[] shipments;

    #endregion

    #region ctor
    public DeliveryCenter()
    {
        shipments = new Shipment[20];
        CenterName = "";
    }

    #endregion


    #region indexers

    public Shipment this[int index]
    {
        get
        {
            if (shipments == null || index < 0 || index >= shipments.Length)
                return default;
            return shipments[index];
        }
        set
        {
            if (shipments != null && index >= 0 && index < shipments.Length)
                shipments[index] = value;
        }
    }

    public Shipment this[string code]
    {
        get
        {
            if (shipments == null || string.IsNullOrWhiteSpace(code))
                return default;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i].TrackingCode == code)
                    return shipments[i];
            }
            return default;
        }
    }
    #endregion

    #region methods


    public bool AddShipment(Shipment s)
    {
        if (shipments == null)
            return false;

        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] == null)
            {
                shipments[i] = s;
                return true;
            }
        }
        return false;
    }



    public bool RemoveShipment(Shipment s)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i].TrackingCode == s.TrackingCode)
            {
                shipments[i] = null;
                return true;
            }
        }
        return false;
    }


    public void PrintAllShipments()
    {
        foreach (Shipment s in shipments)
        {
            if (s == null)
                continue;
            s.PrintShipment();
        }


    }

    public void PrintTrackingStatuses()
    {
        foreach (var shipment in shipments)
        {
            if (shipment == null)
                continue;
            Console.WriteLine(((ITrackable)shipment).getTrackingStatus());
        }
    }

    public void PrintInsurances()
    {
        foreach (var shipment in shipments)
        {
            if (shipment == null)
                continue;
            Console.WriteLine(((IInsurable)shipment).CalculateInsurance());
        }
    }


    #endregion
}


