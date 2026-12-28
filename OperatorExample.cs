using System;

class OperatorExample
{
    public static void OEx()
    {
        //post increment
        // int a = 5, b;
        // b = a++;
        // System.Console.WriteLine("a = {0} and b = {1}", a, b);

        string name = "aakansha", name2;
        name2 = name + "1";

        System.Console.WriteLine(name);


        // float x = 10.5f, y;
        // y = x++;
        // System.Console.WriteLine("x = {0} and y = {1}", x, y);

        //pre increment
        int a = 5, b;
        b = ++a;
        System.Console.WriteLine("a = {0} and b = {1}", a, b);


        //pre increment
        

        // float x = 10.5f, y;
        // y = ++x;
        // System.Console.WriteLine("x = {0} and y = {1}", x, y);


        //pre dicrement
        

        float x = 10.5f, y;
        y = --x;
        System.Console.WriteLine("x = {0} and y = {1}", x, y);

    }
}