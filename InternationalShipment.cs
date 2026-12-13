using System;
namespace SmartDeliverySystem;
public class InternationalShipment : Shipment
{
    private string _destinationCountry = "Unknown";
    private decimal _customsFee;

    // DestinationCountry cannot be null, empty, or whitespace
    public string DestinationCountry
    {
        get { return _destinationCountry; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _destinationCountry = value;
        }
    }

    // CustomsFee must be >= 0
    public decimal CustomsFee
    {
        get { return _customsFee; }
        set
        {
            if (value >= 0)
                _customsFee = value;
        }
    }

    public override string ShipmentType
    {
        get { return "International Shipment"; }
    }

    // Question 4: constructor chaining -> base(...) -> Shipment
    public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    // Question 5: DeliveryFee + (Weight x 5) + CustomsFee
    public override decimal EstimatedCost
    {
        get { return base.EstimatedCost + CustomsFee; }
    }

    // Question 6
    public override void PrintShipment()
    {
        const int width = 20;
        Console.WriteLine(ShipmentType);
        Console.WriteLine();
        PrintBaseFields(width);
        PrintField("Destination Country", DestinationCountry, width);
        PrintField("Customs Fee", $"{CustomsFee} EGP", width);
        PrintField("Estimated Cost", $"{EstimatedCost} EGP", width);
    }

    // Question 11: a VIRTUAL method (children may override it)
    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine("--- Customs Report ---");
        Console.WriteLine($"Tracking Code       : {TrackingCode}");
        Console.WriteLine($"Destination Country : {DestinationCountry}");
        Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
    }
}