using System;
namespace SmartDeliverySystem;
public class DeliveryCenter
{
    private const int Capacity = 20;

    // The shipments array must be private (an empty slot = null)
    private Shipment?[] _shipments = new Shipment?[Capacity];
    private string _centerName = "Unnamed Center";

    public string CenterName
    {
        get { return _centerName; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _centerName = value;
        }
    }

    // Question 7 - AGGREGATION: the Driver is created outside and only assigned here,
    // so it can exist independently of the delivery center.
    public Driver? Driver { get; set; }

    public DeliveryCenter() : this("Unnamed Center")
    {
    }

    public DeliveryCenter(string centerName)
    {
        CenterName = centerName;
    }

    // Integer indexer: invalid index -> getter returns null, setter does nothing
    public Shipment? this[int index]
    {
        get
        {
            if (index >= 0 && index < _shipments.Length)
                return _shipments[index];
            return null;
        }
        set
        {
            if (index >= 0 && index < _shipments.Length)
                _shipments[index] = value;
        }
    }

    // String indexer: first shipment with the matching tracking code, or null
    public Shipment? this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null && _shipments[i]!.TrackingCode == trackingCode)
                    return _shipments[i];
            }
            return null;
        }
    }

    // Adds the shipment to the first available position
    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null)
            return false;

        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] == null)
            {
                _shipments[i] = shipment;
                return true;
            }
        }
        return false; // the center is full
    }

    // Removes the shipment with the given tracking code
    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] != null && _shipments[i]!.TrackingCode == trackingCode)
            {
                _shipments[i] = null;
                return true;
            }
        }
        return false;
    }

    // Question 8: loops through the array and simply calls shipment.PrintShipment().
    // No type-checking: the call is resolved per object at runtime (DYNAMIC BINDING).
    public void PrintAllShipments()
    {
        Console.WriteLine(new string('=', 42));
        Console.WriteLine("Delivery Center");
        Console.WriteLine(new string('=', 42));
        Console.WriteLine();
        Console.WriteLine("Driver : " + (Driver != null ? Driver.FullName : "Not assigned"));
        Console.WriteLine();

        bool any = false;

        for (int i = 0; i < _shipments.Length; i++)
        {
            Shipment? shipment = _shipments[i];
            if (shipment == null)
                continue;

            any = true;
            Console.WriteLine(new string('-', 42));
            Console.WriteLine();
            shipment.PrintShipment();
            Console.WriteLine();
        }

        if (!any)
            Console.WriteLine("No shipments.");

        Console.WriteLine(new string('=', 42));
    }
}