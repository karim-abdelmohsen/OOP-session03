namespace SmartDeliverySystem;
public class Shipment
{
    // Private fields (start with valid default values)
    private string _trackingCode = "UNKNOWN";
    private string _description = "Unknown";
    private decimal _weight = 1;
    private decimal _deliveryFee = 50;

    // TrackingCode: read-only from outside the class
    public string TrackingCode
    {
        get { return _trackingCode; }
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _trackingCode = value;
        }
    }

    // Description: read/write with validation
    public string Description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }

    // Weight: read/write with validation (must be > 0)
    public decimal Weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    // DeliveryFee: public getter, private setter (must be > 0)
    public decimal DeliveryFee
    {
        get { return _deliveryFee; }
        private set
        {
            if (value > 0)
                _deliveryFee = value;
        }
    }

    // Destination (COMPOSITION - Question 7): the address belongs to this shipment only
    public DeliveryAddress Destination { get; set; }

    // ---------------- Question 3: virtual members ----------------

    // EstimatedCost: virtual property, each derived class can calculate its own cost
    public virtual decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }

    // Title of the shipment type (used when printing)
    public virtual string ShipmentType
    {
        get { return "Shipment"; }
    }

    // PrintShipment(): virtual method, every child class overrides it
    public virtual void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine();
        PrintBaseFields();
        PrintField("Estimated Cost", $"{EstimatedCost} EGP");
    }

    // ---------------- Constructors (Question 4: the children chain to these) ----------------

    // First constructor: only trackingCode (chained to the second one)
    public Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    // Second constructor: all values
    public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;

        // Composition: the shipment creates and owns its own address
        Destination = new DeliveryAddress(destination.City, destination.Street, destination.BuildingNumber);
    }

    // ---------------- Methods ----------------

    // Updates the fee only when newFee > 0
    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    // ---------------- Question 3: Method Overloading ----------------

    // Version 1: updates the shipment weight
    public void UpdateWeight(decimal newWeight)
    {
        if (newWeight > 0)
            Weight = newWeight;
    }

    // Version 2: updates the weight after adding the extra packing weight
    public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
    {
        if (newWeight > 0 && extraPackingWeight >= 0)
            Weight = newWeight + extraPackingWeight;
    }

    // ---------------- Printing helpers for the child classes ----------------

    // Prints: Tracking Code, Description, Weight, Delivery Fee
    protected void PrintBaseFields(int labelWidth = 14)
    {
        PrintField("Tracking Code", TrackingCode, labelWidth);
        PrintField("Description", Description, labelWidth);
        PrintField("Weight", $"{Weight} KG", labelWidth);
        PrintField("Delivery Fee", $"{DeliveryFee} EGP", labelWidth);
    }

    protected void PrintField(string label, object value, int labelWidth = 14)
    {
        Console.WriteLine($"{label.PadRight(labelWidth)}: {value}");
    }
}
