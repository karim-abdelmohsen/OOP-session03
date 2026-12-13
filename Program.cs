namespace OOP_session03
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

            a) Method Overloading vs Method Overriding:
            -Overloading: several methods with the SAME NAME but DIFFERENT parameters
              (number, type or order) in the same class. Example: UpdateWeight(decimal) and
              UpdateWeight(decimal, decimal). The return type alone is not enough to overload.
              It is resolved at compile time (compile-time polymorphism).
                - Overriding: a child class gives a NEW implementation to a method of its parent
                  that has the SAME signature(the parent marks it virtual/abstract, the child uses override).
                  Example: PrintShipment() in each shipment type.
                  It is resolved at run time(run-time polymorphism).
            
             b) Static Binding vs Dynamic Binding:
                - Static(early) binding: the method to call is decided at COMPILE TIME based on the
                  declared type / arguments.Used for overloaded methods, static methods, and non-virtual methods.
                - Dynamic(late) binding: the method to call is decided at RUN TIME based on the ACTUAL
                  type of the object. Used for virtual/override methods, e.g.Shipment s = new ExpressShipment(...);
        s.PrintShipment(); runs the ExpressShipment version.
            #endregion
        }
    }
}
