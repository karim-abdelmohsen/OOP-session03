using System;
namespace SmartDeliverySystem;
public class StandardShipment : Shipment
{
    public override string ShipmentType
    {
        get { return "Standard Shipment"; }
    }

    // Question 4: constructor chaining -> base(...) -> Shipment
    public StandardShipment(string trackingCode)
        : base(trackingCode)
    {
    }

    public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    // Question 5: EstimatedCost is NOT overridden here (inherited calculation).

    // Question 6: override PrintShipment()
    public override void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine();
        PrintBaseFields();
        PrintField("Estimated Cost", $"{EstimatedCost} EGP");
    }
}