// Vincent Y. Gutierrez
// 11/24/2025
// Course Project – Week 3 Class Implementation
// File: ServiceRecord.cs
// Description: Represents a single maintenance event for a vehicle.

using System;

public class ServiceRecord : IPrintable
{
    public int ServiceRecordId { get; private set; }
    public int VehicleId { get; set; }
    public DateTime ServiceDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Cost { get; set; }
    public int OdometerReading { get; set; }

    public ServiceRecord(int vehicleId, DateTime date, string description,
                         decimal cost, int odometer)
    {
        VehicleId = vehicleId;
        ServiceDate = date;
        Description = description;
        Cost = cost;
        OdometerReading = odometer;
    }

    public string ToDisplayString()
    {
        return $"{ServiceDate:yyyy-MM-dd}  {Description}, {OdometerReading} mi  -  ${Cost:F2}";
    }
}

