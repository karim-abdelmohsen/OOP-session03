using System;
namespace SmartDeliverySystem;
public sealed class CompletedShipment : Shipment
{
    public override string ShipmentType
    {
        get { return "Completed Shipment"; }
    }

    public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine();
        PrintBaseFields();
        PrintField("Estimated Cost", $"{EstimatedCost} EGP");
    }
}