// Vincent Y. Gutierrez
// 11/24/2025
// Course Project – Week 3 Class Implementation
// File: PassengerCar.cs
// Description: Concrete vehicle type representing a standard passenger car.

public class PassengerCar : VehicleBase
{
    public int SeatingCapacity { get; set; }

    public PassengerCar(int id, string make, string model,
                        int year, int mileage, int seating)
        : base(id, make, model, year, mileage)
    {
        SeatingCapacity = seating;
        VehicleType = "Car";
    }

    public override string GetDisplayName()
    {
        return $"{Year} {Make} {Model} ({SeatingCapacity} seats)";
    }

    public override string ToDisplayString()
    {
        return base.ToDisplayString() +
               $"Seating Capacity: {SeatingCapacity}\n";
    }
}

