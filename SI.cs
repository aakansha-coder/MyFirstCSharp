
using System;
using System.Security.Cryptography.X509Certificates;

class SI
{
  public static void Si()
    {

        float p = 12000;
        float r = 2;
        float t = 2;
        float simpleInterest = (p * r * t) / 100;

        System.Console.WriteLine("simple interest is {0}", simpleInterest);
    }
}

