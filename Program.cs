namespace SmartDeliverySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question(1)
            /* Part 01 - Question 1: Overloading, Overriding, and Binding
               a) What is the difference between Method Overloading and Method Overriding?
               b) What is the difference between Static Binding and Dynamic Binding?
            */

            //    a) Method Overloading vs Method Overriding:
            //    -Overloading: several methods with the SAME NAME but DIFFERENT parameters
            //      (number, type or order) in the same class. Example: UpdateWeight(decimal) and
            //      UpdateWeight(decimal, decimal). The return type alone is not enough to overload.
            //      It is resolved at compile time (compile-time polymorphism).
            //        - Overriding: a child class gives a NEW implementation to a method of its parent
            //          that has the SAME signature(the parent marks it virtual/abstract, the child uses override).
            //          Example: PrintShipment() in each shipment type.
            //          It is resolved at run time(run-time polymorphism).

            //     b) Static Binding vs Dynamic Binding:
            //        - Static(early) binding: the method to call is decided at COMPILE TIME based on the
            //          declared type / arguments.Used for overloaded methods, static methods, and non-virtual methods.
            //        - Dynamic(late) binding: the method to call is decided at RUN TIME based on the ACTUAL
            //          type of the object. Used for virtual/override methods, e.g.Shipment s = new ExpressShipment(...);
            //s.PrintShipment(); runs the ExpressShipment version.
            #endregion
            #region Question(2)
            /* Part 01 - Question 2: Sealed Classes and Methods
               a) What is the purpose of the sealed keyword when applied to a class?
               b) What is the difference between a sealed class and a sealed method?
               c) Can a sealed method be overridden? Why?
            */

            //a) A sealed class can NOT be inherited.It is used when the class is complete/final
            //   and we do not want anyone to extend or change its behavior(design safety, security;
            //   it can also help the compiler optimize). Example: CompletedShipment.

            //b) - A sealed class: the whole class is closed for inheritance(no child classes at all).
            //   - A sealed method: it is an override method marked sealed. The class itself can still
            //      be inherited, but classes below it can not override THAT method again.
            //      The other members of the class can still be overridden.

            // c) No.A sealed method can not be overridden, because "sealed" means "this is the final
            //    implementation" - the compiler gives an error (CS0239) if a child tries to override it.
            //    Note: sealed can only be applied to a method that already overrides a virtual method.
            #endregion
            #region Question(3)
            /* Part 02 - Practical - 1. Update the Shipment Class
               Keep every member from Assignment 02, then make two members polymorphic:
                 - EstimatedCost -> a virtual property so each derived class can calculate its own cost.
                 - PrintShipment() -> a virtual method. Every child class will override it.
               Method Overloading - add two versions of the weight-update method:
                 1) Updates the shipment weight.
                 2) Updates the shipment weight after adding the extra packing weight.
            */
            //Console.WriteLine("--- Question 3: Shipment (virtual members + UpdateWeight overloads) ---");
            //DeliveryAddress q3Address = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            //Shipment q3Shipment = new Shipment("SH-100", "Laptop", 3, 80, q3Address);
            //q3Shipment.PrintShipment();                 // virtual method
            //Console.WriteLine();
            //q3Shipment.UpdateWeight(5);                 // overload 1
            //Console.WriteLine("After UpdateWeight(5)      : " + q3Shipment.Weight + " KG");
            //q3Shipment.UpdateWeight(5, 0.5m);           // overload 2 (5 + 0.5 packing)
            //Console.WriteLine("After UpdateWeight(5, 0.5) : " + q3Shipment.Weight + " KG");
            #endregion
            #region Question(4)
            /* Part 02 - Practical - 2. Constructor Chaining
               Every derived class calls the base Shipment constructor with base(...) instead of
               repeating its initialization code.
                 StandardShipment      -> base(...) -> Shipment
                 ExpressShipment       -> base(...) -> Shipment
                 InternationalShipment -> base(...) -> Shipment
            */
            //Console.WriteLine("\n--- Question 4: Constructor Chaining ---");
            //DeliveryAddress q4Address = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            //StandardShipment q4Default = new StandardShipment("STD-DEF");   // chains to Shipment(trackingCode)
            //Console.WriteLine($"Default Standard: {q4Default.Description}, {q4Default.Weight} KG, {q4Default.DeliveryFee} EGP");
            //StandardShipment q4Standard = new StandardShipment("STD-1", "Book", 1, 30, q4Address);
            //ExpressShipment q4Express = new ExpressShipment("EXP-1", "Phone", 2, 60, q4Address, 30);
            //InternationalShipment q4Intl = new InternationalShipment("INT-1", "TV", 8, 120, q4Address, "Germany", 100);
            //Console.WriteLine($"{q4Standard.TrackingCode} / {q4Express.TrackingCode} / {q4Intl.TrackingCode} were all initialized by Shipment's constructor.");
            #endregion
            #region Question(5)
            /* Part 02 - Practical - 3. Override EstimatedCost
               StandardShipment      : uses the inherited calculation, unmodified
               ExpressShipment       : DeliveryFee + (Weight x 5) + ExtraFee
               InternationalShipment : DeliveryFee + (Weight x 5) + CustomsFee
            */
            //Console.WriteLine("\n--- Question 5: Override EstimatedCost ---");
            //DeliveryAddress q5Address = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            //StandardShipment q5Standard = new StandardShipment("SH001", "Laptop", 3, 80, q5Address);
            //ExpressShipment q5Express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, q5Address, 30);
            //InternationalShipment q5Intl = new InternationalShipment("SH003", "Television", 8, 120, q5Address, "Germany", 100);
            //Console.WriteLine("Standard      : " + q5Standard.EstimatedCost + " EGP");   // 80 + 3x5 = 95
            //Console.WriteLine("Express       : " + q5Express.EstimatedCost + " EGP");    // 60 + 2x5 + 30 = 100
            //Console.WriteLine("International : " + q5Intl.EstimatedCost + " EGP");       // 120 + 8x5 + 100 = 260
            #endregion
            #region Question(6)
            /* Part 02 - Practical - 4. Override PrintShipment()
               Every derived class overrides PrintShipment(). Base fields are inherited;
               each row below is additional to the base set.
                 Field                                      Standard  Express  International
                 Tracking / Description / Weight / Fee         yes      yes       yes
                 Estimated Cost                                yes      yes       yes
                 Extra Fee                                      -       yes        -
                 Destination Country                            -        -        yes
                 Customs Fee                                    -        -        yes
            */
            //Console.WriteLine("\n--- Question 6: Override PrintShipment() ---");
            //DeliveryAddress q6Address = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            //StandardShipment q6Standard = new StandardShipment("SH001", "Laptop", 3, 80, q6Address);
            //ExpressShipment q6Express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, q6Address, 30);
            //InternationalShipment q6Intl = new InternationalShipment("SH003", "Television", 8, 120, q6Address, "Germany", 100);
            //q6Standard.PrintShipment();
            //Console.WriteLine();
            //q6Express.PrintShipment();
            //Console.WriteLine();
            //q6Intl.PrintShipment();
            #endregion
            #region Question(7)
            /* Part 02 - Practical - 5. Class Relationships
               Aggregation - create a Driver class (DriverId, FullName, PhoneNumber), then add a Driver
               property to DeliveryCenter. The driver must be able to exist independently of the delivery center.
               Composition - every Shipment owns exactly one DeliveryAddress. It cannot outlive its shipment.
            */
            Console.WriteLine("\n--- Question 7: Aggregation & Composition ---");
            Driver q7Driver = new Driver(1, "Ahmed Mohamed", "01012345678");
            DeliveryCenter? q7Center = new DeliveryCenter("Aggregation Center");
            q7Center.Driver = q7Driver;
            q7Center = null;  
            Console.WriteLine("Center removed, but the driver still exists: " + q7Driver.FullName);  
            DeliveryAddress q7Address = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            Shipment q7Shipment = new Shipment("SH-777", "Box", 2, 40, q7Address);
            q7Address.City = "Giza"; 
            Console.WriteLine("Shipment's own address: " + q7Shipment.Destination.GetFullAddress());
            #endregion
            #region Question(8)
            /* Part 02 - Practical - 6. Update DeliveryCenter
               Keep: the Shipment array, AddShipment(), RemoveShipment(), and both indexers.
               Modify PrintAllShipments() to loop through the array and simply call
               shipment.PrintShipment(); - no manual type-checking. That single call resolving to a
               different method per object is dynamic binding.
            */
            //Console.WriteLine("\n--- Question 8: DeliveryCenter.PrintAllShipments() ---");
            //DeliveryCenter q8Center = new DeliveryCenter("Demo Center");
            //q8Center.Driver = new Driver(2, "Omar Ali", "01111111111");
            //q8Center.AddShipment(new StandardShipment("S-1", "Book", 1, 30, new DeliveryAddress("Cairo", "Tahrir Street", 15)));
            //q8Center.AddShipment(new ExpressShipment("E-1", "Phone", 2, 60, new DeliveryAddress("Cairo", "Tahrir Street", 15), 30));
            //Console.WriteLine("Search 'E-1' => " + q8Center["E-1"]?.Description);
            //Console.WriteLine("Remove 'XXX' => " + q8Center.RemoveShipment("XXX"));
            //q8Center.PrintAllShipments();
            #endregion
            #region Question(9)
            /* Part 02 - Practical - 7. Create DeliveryHelper
               A static class with one method: void PrintShipmentDetails(Shipment shipment).
               It calls shipment.PrintShipment(); - whichever override matches the object's real
               type runs automatically.
            */
            //Console.WriteLine("\n--- Question 9: DeliveryHelper ---");
            //ExpressShipment q9Express = new ExpressShipment("E-9", "Phone", 2, 60, new DeliveryAddress("Cairo", "Tahrir Street", 15), 30);
            //DeliveryHelper.PrintShipmentDetails(q9Express);   
            #endregion
            #region Question(10)
            /* Part 02 - Practical - 8. Sealed Class
               Create CompletedShipment, inheriting from Shipment, and mark the class sealed.
            */
            //Console.WriteLine("\n--- Question 10: Sealed Class ---");
            //CompletedShipment q10Completed = new CompletedShipment("C-1", "Delivered Box", 2, 40, new DeliveryAddress("Cairo", "Tahrir Street", 15));
            //q10Completed.PrintShipment();
            #endregion
            #region Question(11)
            /* Part 02 - Practical - 9. Sealed Method
               In InternationalShipment, add a virtual GenerateCustomsReport().
               In PriorityInternationalShipment (inherits from InternationalShipment), override it
               and mark that override sealed.
            */
            //Console.WriteLine("\n--- Question 11: Sealed Method ---");
            //InternationalShipment q11Normal = new InternationalShipment("I-1", "TV", 8, 120, new DeliveryAddress("Berlin", "Hauptstrasse", 42), "Germany", 100);
            //InternationalShipment q11Priority = new PriorityInternationalShipment("P-1", "TV", 8, 120, new DeliveryAddress("Berlin", "Hauptstrasse", 42), "Germany", 100);
            //q11Normal.GenerateCustomsReport();    
            //q11Priority.GenerateCustomsReport();
            #endregion
            #region Question(12)
            /* Part 02 - Practical - 10. Main() Checklist
               a. Create a Driver.
               b. Create a DeliveryCenter.
               c. Assign the Driver to the DeliveryCenter.
               d. Create one StandardShipment.
               e. Create one ExpressShipment.
               f. Create one InternationalShipment.
               g. Add all shipments to the DeliveryCenter.
               h. Print all shipments using PrintAllShipments().
               i. Call DeliveryHelper.PrintShipmentDetails() for each shipment.
               j. Demonstrate both versions of UpdateWeight().
               k. Build a Shipment[] holding mixed types and print all of them in a loop.
               l. Demonstrate the sealed class and sealed method (comments or code).
            */
            Console.WriteLine("\n================ Smart Delivery Management System ================\n");

            // a) Create a Driver
            Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");

            // b) Create a DeliveryCenter
            DeliveryCenter center = new DeliveryCenter("Cairo Center");

            // c) Assign the Driver to the DeliveryCenter (aggregation)
            center.Driver = driver;

            // d) + e) + f) Create the three shipments
            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Alexandria", "Corniche Street", 7), 30);
            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, new DeliveryAddress("Berlin", "Hauptstrasse", 42), "Germany", 100);

            // g) Add all shipments to the DeliveryCenter
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // h) Print all shipments using PrintAllShipments()
            center.PrintAllShipments();

            // i) Call DeliveryHelper.PrintShipmentDetails() for each shipment
            Console.WriteLine();
            Console.WriteLine("Printing Using DeliveryHelper...");
            Console.WriteLine();
            Shipment[] helperList = { standard, express, international };
            foreach (Shipment item in helperList)
            {
                DeliveryHelper.PrintShipmentDetails(item);
                Console.WriteLine();
                Console.WriteLine($"{item.ShipmentType} Printed Successfully.");
                Console.WriteLine();
            }
            Console.WriteLine(new string('=', 42));

            // j) Demonstrate both versions of UpdateWeight()
            Console.WriteLine();
            Console.WriteLine("Updating Weight...");
            Console.WriteLine();
            Console.WriteLine($"Original Weight : {standard.Weight} KG");
            standard.UpdateWeight(5);
            Console.WriteLine();
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");
            standard.UpdateWeight(5, 0.5m);
            Console.WriteLine();
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");
            Console.WriteLine();
            Console.WriteLine(new string('=', 42));

            // k) Shipment[] holding mixed types, printed in a loop (dynamic binding)
            Console.WriteLine();
            Console.WriteLine("Printing Using Shipment[]...");
            Console.WriteLine();
            Shipment[] mixedShipments = { standard, express, international };
            foreach (Shipment item in mixedShipments)
            {
                item.PrintShipment();
                Console.WriteLine();
            }
            Console.WriteLine(new string('=', 42));

            // l) Sealed class and sealed method
            Console.WriteLine();
            Console.WriteLine("Sealed Class & Sealed Method...");
            Console.WriteLine();
            // Sealed class: CompletedShipment can not be inherited (class X : CompletedShipment {} -> CS0509).
            CompletedShipment completed = new CompletedShipment("SH004", "Delivered Box", 2, 40, new DeliveryAddress("Cairo", "Tahrir Street", 15));
            completed.PrintShipment();
            Console.WriteLine();
            // Sealed method: PriorityInternationalShipment.GenerateCustomsReport() can not be overridden again (CS0239).
            PriorityInternationalShipment priority = new PriorityInternationalShipment("SH005", "Television", 8, 120, new DeliveryAddress("Berlin", "Hauptstrasse", 42), "Germany", 100);
            priority.GenerateCustomsReport();
            Console.WriteLine();
            Console.WriteLine(new string('=', 42));
            #endregion



        }
    }
}
