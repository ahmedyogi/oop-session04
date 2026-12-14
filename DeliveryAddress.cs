using System;

namespace ConsoleApp1;

public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;
    public DeliveryAddress()
    {
        City = "";
        Street = "";
        BuildingNumber = 0;

    }

    public DeliveryAddress(string City, string street, int BuildingNumber)
    {
        this.City = City;
        this.Street = street;
        this.BuildingNumber = BuildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{BuildingNumber} {Street} {City}";
    }

    public override string ToString()
    {
        return $"{BuildingNumber} {Street} {City}";
    }
}