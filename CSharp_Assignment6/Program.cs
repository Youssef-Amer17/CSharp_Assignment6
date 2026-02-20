namespace CSharp_Assignment6
{
    #region First Project
    //internal class Program
    //{

    //// Implement IComparable for sorting and ICloneable for cloning
    //public class Point3D : IComparable, ICloneable
    //{
    //    public int X { get; set; }
    //    public int Y { get; set; }
    //    public int Z { get; set; }

    //    // 1. Constructor Chaining 
    //    public Point3D() : this(0, 0, 0) { }
    //    public Point3D(int x) : this(x, 0, 0) { }
    //    public Point3D(int x, int y) : this(x, y, 0) { }

    //    public Point3D(int x, int y, int z)
    //    {
    //        X = x;
    //        Y = y;
    //        Z = z;
    //    }

    //    // 2. Override ToString Function
    //    public override string ToString()
    //    {
    //        return $"Point Coordinates: ({X}, {Y}, {Z})";
    //    }

    //    // 5. Implementing CompareTo for Sorting based on X then Y
    //    public int CompareTo(object obj)
    //    {
    //        if (obj is Point3D otherPoint)
    //        {
    //            // First compare by X
    //            if (this.X != otherPoint.X)
    //                return this.X.CompareTo(otherPoint.X);

    //            // If X is the same, compare by Y
    //            return this.Y.CompareTo(otherPoint.Y);
    //        }
    //        return 1;
    //    }

    //    // 6. Implementing ICloneable
    //    public object Clone()
    //    {
    //        return new Point3D(this.X, this.Y, this.Z);
    //    }
    //}
    //static void Main(string[] args)
    //{
    //    // 3. Read Coordinates from User securely
    //    Console.WriteLine("Enter coordinates for P1 (X, Y, Z):");
    //    int.TryParse(Console.ReadLine(), out int x1);
    //    int.TryParse(Console.ReadLine(), out int y1);
    //    int.TryParse(Console.ReadLine(), out int z1);
    //    Point3D P1 = new Point3D(x1, y1, z1);

    //    Console.WriteLine("Enter coordinates for P2 (X, Y, Z):");
    //    int x2 = Convert.ToInt32(Console.ReadLine()); // Using Convert as requested
    //    int y2 = int.Parse(Console.ReadLine());       // Using Parse as requested
    //    int.TryParse(Console.ReadLine(), out int z2); // Using TryParse as requested
    //    Point3D P2 = new Point3D(x2, y2, z2);

    //    // Print P1 using overridden ToString
    //    Console.WriteLine(P1.ToString());

    //    // Array Sorting Example [cite: 56]
    //    Point3D[] points = { P1, P2, new Point3D(5, 5, 5), new Point3D(1, 10, 2) };
    //    Array.Sort(points); // This works because we implemented IComparable

    //    Console.WriteLine("\nSorted Points:");
    //    foreach (var p in points)
    //    {
    //        Console.WriteLine(p);
    //    }
    //}
    //}
    #endregion

    #region Second Project
    //// Making the class and methods static means you don't need to instantiate it
    //public static class Maths
    //{
    //    public static double Add(double a, double b) => a + b;
    //    public static double Subtract(double a, double b) => a - b;
    //    public static double Multiply(double a, double b) => a * b;
    //    public static double Divide(double a, double b) => b != 0 ? a / b : 0;
    //}

    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        // Calling methods directly from the Class name without creating an object
    //        Console.WriteLine($"Add: {Maths.Add(10, 5)}");
    //        Console.WriteLine($"Subtract: {Maths.Subtract(10, 5)}");
    //        Console.WriteLine($"Multiply: {Maths.Multiply(10, 5)}");
    //        Console.WriteLine($"Divide: {Maths.Divide(10, 5)}");
    //    }
    //}
    #endregion

    #region Third Project

    //public class Duration
    //{
    //    // 1. Attributes
    //    public int Hours { get; set; }
    //    public int Minutes { get; set; }
    //    public int Seconds { get; set; }

    //    // Constructor 1: Direct Assignment
    //    public Duration(int hours, int minutes, int seconds)
    //    {
    //    Hours = hours;
    //    Minutes = minutes;
    //    Seconds = seconds;
    //    }

    //    // Constructor 2: Calculate from total seconds
    //    public Duration(int totalSeconds)
    //    {
    //    Hours = totalSeconds / 3600;      // 1 hour = 3600 seconds
    //    totalSeconds %= 3600;             // Get the remaining seconds after extracting hours
    //    Minutes = totalSeconds / 60;      // 1 minute = 60 seconds
    //    Seconds = totalSeconds % 60;      // Remaining seconds
    //    }

    //    // 2. Override System.Object Members
    //    public override string ToString()
    //    {
    //    // Conditional formatting to match the exact output requested in the assignment
    //        if (Hours > 0)
    //            return $"Hours: {Hours}, Minutes: {Minutes}, Seconds: {Seconds}";
    //        else if (Minutes > 0)
    //            return $"Minutes: {Minutes}, Seconds: {Seconds}";
    //        else
    //            return $"Seconds: {Seconds}";
    //    }

    //    public override bool Equals(object obj)
    //    {
    //        if (obj is Duration otherDuration)
    //        {
    //            return this.Hours == otherDuration.Hours &&
    //                   this.Minutes == otherDuration.Minutes &&
    //                   this.Seconds == otherDuration.Seconds;
    //        }
    //        return false;
    //    }

    //    public override int GetHashCode()
    //    {
    //        // Standard way to generate a unique hash based on object properties
    //        return HashCode.Combine(Hours, Minutes, Seconds);
    //    }
    //    static void Main(string[] args)
    //    {
    //        // Testing Constructor 1
    //        Duration d1 = new Duration(1, 30, 45);
    //        Console.WriteLine(d1); // Expected: Hours: 1, Minutes: 30, Seconds: 45

    //        // Testing Constructor 2 with total seconds for 1 hour, 30 minutes, and 45 seconds
    //        int totalSeconds = (1 * 3600) + (30 * 60) + 45; // 5445 seconds
    //        Duration d2 = new Duration(totalSeconds);
    //        Console.WriteLine(d2); // Expected: Hours: 1, Minutes: 30, Seconds: 45

    //        // Testing Equals method
    //        Console.WriteLine($"d1 equals d2: {d1.Equals(d2)}"); // Expected: True

    //        // Testing GetHashCode method
    //        Console.WriteLine($"d1 HashCode: {d1.GetHashCode()}");
    //        Console.WriteLine($"d2 HashCode: {d2.GetHashCode()}");
    //    }
    //}
    #endregion

}
