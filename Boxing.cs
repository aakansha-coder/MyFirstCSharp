using System;

class Boxing
{
    public static void Box()
    {
        int a = 10;
        int b;
        object o;
        o = a; //boxing
        System.Console.WriteLine(o);
        b = (int)o; //unboxing
         System.Console.WriteLine(b);
    }
}