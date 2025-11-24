// Vincent Y. Gutierrez
// 11/24/2025
// Course Project – Week 3 Class Implementation
// File: Truck.cs
// Description: Concrete vehicle type representing a truck.

public class Truck : VehicleBase
{
    public int TowingCapacity { get; set; }      // pounds
    public int BedLengthInFeet { get; set; }     // feet

    public Truck(int id, string make, string model, int year,
                 int mileage, int towingCapacity, int bedLength)
        : base(id, make, model, year, mileage)
    {
        VehicleType = "Truck";
        TowingCapacity = towingCapacity;
        BedLengthInFeet = bedLength;
    }

    public override string GetDisplayName()
    {
        return $"{Year} {Make} {Model} (Towing: {TowingCapacity} lbs)";
    }

    public override string ToDisplayString()
    {
        return base.ToDisplayString() +
               $"Towing Capacity: {TowingCapacity} lbs\n" +
               $"Bed Length: {BedLengthInFeet} ft\n";
    }
}

