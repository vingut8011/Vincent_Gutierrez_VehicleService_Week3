// Vincent Y. Gutierrez
// 11/24/2025
// Course Project – Week 3 Class Implementation
// File: IVehicle.cs
// Description: Interface that defines the contract for all vehicle types.

public interface IVehicle
{
    int VehicleId { get; }
    string Make { get; set; }
    string Model { get; set; }
    int Year { get; set; }
    int Mileage { get; set; }
    string VehicleType { get; }

    string GetDisplayName();
    void UpdateMileage(int newMileage);
}
