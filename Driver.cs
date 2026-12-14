using System;

namespace ConsoleApp1;

public class Driver
{
    public int DriverId { get; set; }
    public string FullName { get; set; }
    public int PhoneNumber { get; set; }

    public Driver(string name)
    {
        FullName = name;
    }
}
