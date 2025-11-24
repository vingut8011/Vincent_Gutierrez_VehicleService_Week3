// Vincent Y. Gutierrez
// 11/24/2025
// Course Project – Week 3 Class Implementation
// File: Garage.cs
// Description: Represents an in-memory collection of vehicles and
//              provides simple lookup operations.

using System.Collections.Generic;
using System.Linq;

public class Garage
{
    public List<VehicleBase> Vehicles { get; } = new List<VehicleBase>();

    public void AddVehicle(VehicleBase vehicle)
    {
        Vehicles.Add(vehicle);
    }

    public VehicleBase? FindVehicleById(int id)
    {
        return Vehicles.FirstOrDefault(v => v.VehicleId == id);
    }

    public IList<VehicleBase> GetAllVehicles()
    {
        return Vehicles.ToList();
    }
}

