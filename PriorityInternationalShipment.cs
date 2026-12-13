using System;
namespace SmartDeliverySystem;
public class PriorityInternationalShipment : InternationalShipment
{
    public override string ShipmentType
    {
        get { return "Priority International Shipment"; }
    }

    // Constructor chaining -> base(...) -> InternationalShipment -> Shipment
    public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
    {
    }

    // SEALED METHOD: it overrides the parent's virtual method, but any class that
    // inherits from PriorityInternationalShipment can NOT override it again.
    public sealed override void GenerateCustomsReport()
    {
        Console.WriteLine("--- Priority Customs Report (fast-track clearance) ---");
        Console.WriteLine($"Tracking Code       : {TrackingCode}");
        Console.WriteLine($"Destination Country : {DestinationCountry}");
        Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
    }
}