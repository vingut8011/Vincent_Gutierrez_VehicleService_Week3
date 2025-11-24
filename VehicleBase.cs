// Vincent Y. Gutierrez
// 11/24/2025
// Course Project – Week 3 Class Implementation
// File: VehicleBase.cs
// Description: Abstract base class for all vehicle types. Implements
//              IVehicle and IPrintable and owns a list of ServiceRecord
//              objects (composition).

using System.Collections.Generic;

public abstract class VehicleBase : IVehicle, IPrintable
{
    public int VehicleId { get; private set; }
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Mileage { get; set; }
    public string VehicleType { get; protected set; } = string.Empty;

    // Composition: a vehicle HAS a service history
    public List<ServiceRecord> ServiceHistory { get; } = new List<ServiceRecord>();

    protected VehicleBase(int id, string make, string model,
                          int year, int mileage)
    {
        VehicleId = id;
        Make = make;
        Model = model;
        Year = year;
        Mileage = mileage;
    }

    public void UpdateMileage(int newMileage)
    {
        if (newMileage >= Mileage)
        {
            Mileage = newMileage;
        }
    }

    public void AddServiceRecord(ServiceRecord record)
    {
        ServiceHistory.Add(record);
    }

    public abstract string GetDisplayName();

    public virtual string ToDisplayString()
    {
        string info =
            $"{Year} {Make} {Model}\n" +
            $"Mileage: {Mileage:n0} miles\n" +
            $"Type: {VehicleType}\n";

        if (ServiceHistory.Count == 0)
        {
            info += "Service History: None\n";
        }
        else
        {
            info += "Service History:\n";
            foreach (var record in ServiceHistory)
            {
                info += "  • " + record.ToDisplayString() + "\n";
            }
        }

        return info;
    }
}

