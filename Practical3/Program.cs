using System;

delegate void Message();

class Demo
{
    public void Welcome()
    {
        Console.WriteLine("Welcome Students");

    }
    public void Learn()
    {
        Console.WriteLine("Learning C# Delegates");

    }
    public void Thankyou()
    {
        Console.WriteLine("Thank you students");
    }
    class Program
    {
        static void Main()
        {
            Demo d = new Demo();
            Message obj;

            obj = d.Welcome;
            obj += d.Learn;
            obj += d.Thankyou;

            obj();

        }

    }
}
