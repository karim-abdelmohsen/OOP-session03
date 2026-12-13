using System;
namespace SmartDeliverySystem;
public class ExpressShipment : Shipment
{
    private decimal _extraFee;

    // ExtraFee must be >= 0 (invalid value -> keep the previous valid value)
    public decimal ExtraFee
    {
        get { return _extraFee; }
        set
        {
            if (value >= 0)
                _extraFee = value;
        }
    }

    public override string ShipmentType
    {
        get { return "Express Shipment"; }
    }

    // Question 4: constructor chaining -> base(...) -> Shipment
    public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    // Question 5: DeliveryFee + (Weight x 5) + ExtraFee
    public override decimal EstimatedCost
    {
        get { return base.EstimatedCost + ExtraFee; }
    }

    // Question 6
    public override void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine();
        PrintBaseFields();
        PrintField("Extra Fee", $"{ExtraFee} EGP");
        PrintField("Estimated Cost", $"{EstimatedCost} EGP");
    }
}