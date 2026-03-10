namespace G_NET_26_OOP_6
{
    internal class Program
    {
        static void Main(string[] args)
        {



            #region Q1 : Abstraction vs Encapsulation

            /*
            Abstraction in OOP:

            Abstraction is about exposing only what matters and hiding unnecessary details.
            It focuses on designing classes so that users interact with a clear interface
            without needing to understand the internal complexity.

            In other words:
            Abstraction = WHAT the object does.


            Encapsulation:

            Encapsulation is about protecting data by controlling access to it
            using access modifiers like private, public, and protected.

            In other words:
            Encapsulation = HOW the data is protected.


            Difference:

            Abstraction focuses on design and behavior exposure.
            Encapsulation focuses on data protection and access control.

            So:

            Abstraction → WHAT to show
            Encapsulation → HOW to protect


            Real-World Example:

            ATM Machine

            Abstraction:
            The user only sees options like Withdraw, Deposit, Check Balance.
            The internal banking operations are hidden.

            Encapsulation:
            The account balance is stored internally and cannot be accessed directly.
            It can only be modified through specific methods like Withdraw() or Deposit().

            */

            #endregion



            #region Q2 : Difference between Abstract Class and Interface

            /*
            Interface vs Abstract Class

            Interface:
            Defines roles and capabilities.

            Abstract Class:
            Defines identity and shared behavior.


            Key Differences:

            1) Implementation

            Interface:
            100% abstract (no implementation).

            Abstract Class:
            Can contain both abstract members and implemented members.


            2) Purpose

            Interface:
            Represents something an object can do.

            Abstract Class:
            Represents what an object is.


            3) Multiple Inheritance

            A class can implement multiple interfaces.

            A class can inherit from only one abstract class.


            4) Shared Behavior

            Interfaces define a contract only.

            Abstract classes can share common logic between derived classes.


            When to use each:

            Use an Interface:
            When defining capabilities that different unrelated classes may implement.

            Example:
            IPrintable
            IComparable
            INotification


            Use an Abstract Class:
            When several related classes share common behavior and identity.

            Example:
            Vehicle
            Shape
            Payment

            */

            #endregion



            #region Q3 : Code Analysis

            /*
            a)

            Appliance a = new Appliance("LG");

            This is NOT allowed.

            Reason:
            Appliance is an abstract class and abstract classes cannot be instantiated.
            They are meant to be inherited by derived classes.

            Correct usage:

            Appliance a = new WashingMachine("LG");


            


            b) Difference between the methods:

            PowerConsumption()

            public abstract double PowerConsumption();

            This is an abstract method.
            It has no implementation in the base class.
            Every derived class must provide its own implementation.


            Status()

            public virtual string Status() => "Standby";

            This is a virtual method.
            It has a default implementation but derived classes can override it.


            Label()

            public string Label()

            This is a concrete method.
            It has a full implementation and is shared by all derived classes.


            Why this design?

            PowerConsumption is abstract because each appliance calculates power differently.

            Status is virtual because most appliances may share the same default status
            but some may override it.

            Label is concrete because it represents shared behavior used by all appliances.


            


            c)

            If Status() is called on a Toaster object:

            It will return:

            "Standby"

            Reason:
            The Toaster class does not override the Status() method,
            so it uses the base class implementation.

            */

            #endregion



            #region Q4 : Partial Classes, Partial Methods, Extension Methods

            /*
            a) Partial Class

            A partial class allows you to split a single class definition
            across multiple files, and the compiler merges them into one class.

            Developers split classes into multiple files to:

            • Organize large classes
            • Separate concerns (logic, logging, etc.)
            • Work more easily in teams


            


            b) Partial Method

            A partial method is declared in one part of a partial class
            and optionally implemented in another part.

            If the implementation is removed,
            the code will still compile.

            Reason:
            If a partial method is not implemented,
            the compiler removes the call entirely.


            


            c) Extension Method

            An extension method allows you to add new methods
            to an existing type without modifying its source code.


            Rules for creating an extension method:

            1) It must be inside a static class.

            2) The method itself must be static.

            3) The first parameter must use the "this" keyword
               to specify the type being extended.


            Example:

            public static string ToCurrency(this double value)


            


            d) Output of the code

            Calculator calc = new Calculator();
            double result = calc.Add(19.5, 0.5);
            Console.WriteLine(result.ToCurrency());


            Step 1:

            19.5 + 0.5 = 20


            Step 2:

            OnCalculated(20) is executed and prints:

            Log: result = 20


            Step 3:

            ToCurrency() formats the number as currency.


            Final Output:

            Log: result = 20
            $20.00

            */

            #endregion


          
                Cinema cinema = new Cinema();
                cinema.Open();

                // Ticket t = new Ticket("Test",100); // ERROR

                Ticket t1 = new StandardTicket("Inception", 80, "A5");
                Ticket t2 = new VIPTicket("Avengers", 200, true, 50);
                Ticket t3 = new IMAXTicket("Dune", 130, true);

                t1.Book();
                t2.Book();
                t3.Book();

                cinema.AddTicket(t1);
                cinema.AddTicket(t2);
                cinema.AddTicket(t3);

                cinema.PrintAllTickets();

                Console.WriteLine("\n--- Polymorphism ---");

                Ticket[] arr = cinema.GetTickets();

                foreach (var t in arr)
                {
                    Console.WriteLine($"{t.GetType().Name} => Final Price: {t.CalculateFinalPrice():F2}");
                }

                Console.WriteLine("\n--- Extension Method: Receipt ---");
                Console.WriteLine(t2.GenerateReceipt());

                Console.WriteLine("\n--- Extension Method: Total Revenue ---");
                Console.WriteLine($"Total Revenue: {arr.TotalRevenue():F2}");

                cinema.Close();
            }
        }
}
