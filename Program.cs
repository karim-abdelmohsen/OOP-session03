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

            a) A sealed class can NOT be inherited.It is used when the class is complete/final
               and we do not want anyone to extend or change its behavior(design safety, security;
               it can also help the compiler optimize). Example: CompletedShipment.

            b) - A sealed class: the whole class is closed for inheritance(no child classes at all).
               - A sealed method: it is an override method marked sealed. The class itself can still
                  be inherited, but classes below it can not override THAT method again.
                  The other members of the class can still be overridden.

             c) No.A sealed method can not be overridden, because "sealed" means "this is the final
                implementation" - the compiler gives an error (CS0239) if a child tries to override it.
                Note: sealed can only be applied to a method that already overrides a virtual method.
            #endregion

        }
}
}
