using System;
using System.Security.Cryptography;
using System.Text;
using ConsoleApp1;



internal class Program
{
    static void Main(string[] args)
    {
        #region part 1
        /*
            Q1
            a) abstraction is hiding the unnececary data from the user
            b) because it reduces complexity of the code 


            Q2)
            a)
               abstract class is a class that cannot be instantiated and has abstract and default methods
               interface is a contract that makes anyone implements it follow a behavior

            b)when i want unrealated classes to share the same behavior, or when i want to implement more than one interface

            c)no it can't,yes it can


        */


        #endregion

        DeliveryAddress deliveryAddress1 = new("CAIRO", "HARAM", 1);
        DeliveryAddress deliveryAddress2 = new("CAIRO", "FAISAL", 2);
        DeliveryAddress deliveryAddress3 = new("CAIRO", "TERSA", 3);
        StandardShipment standardShipment = new("SH001", "LAPTOP", 12, 10, deliveryAddress1);
        ExpressShipment expressShipment = new("SHOO2", "PHONE", 8, 20, deliveryAddress2);
        InternationalShipment internationalShipment = new("USA", 12.3, "SH003", "CHAIR", 15, 10, deliveryAddress3);
        DeliveryCenter deliveryCenter = new();
        deliveryCenter.AddShipment(standardShipment);
        deliveryCenter.AddShipment(expressShipment);
        deliveryCenter.AddShipment(internationalShipment);

        Console.WriteLine("Printing Shipment details:");
        Console.WriteLine("");
        deliveryCenter.PrintAllShipments();

        Console.WriteLine("====================================================");
        Console.WriteLine("Printing Shipment statuses:");
        deliveryCenter.PrintTrackingStatuses();
        Console.WriteLine("====================================================");
        Console.WriteLine("Printing Shipment Insurances:");

        deliveryCenter.PrintInsurances();

        ITrackable[] trackables = { standardShipment, expressShipment, internationalShipment };
        foreach (var trackable in trackables)
        {
            Console.WriteLine(trackable.getTrackingStatus());
        }

        IInsurable[] insurables = { standardShipment, expressShipment, internationalShipment };
        foreach (var insurable in insurables)
        {
            Console.WriteLine(insurable.CalculateInsurance());
        }
        Console.ReadLine();

    }



}