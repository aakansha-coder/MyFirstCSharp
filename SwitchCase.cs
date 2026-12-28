using System;

class SwitchCase
{
    public static void Scs()
    {
        char ch = 'B';
        switch (ch)
        {
            case 'A':
            case 'E':
            case 'I':
            case 'O':
            case 'U':
            Console.WriteLine("Vowel");
            break;
        default:
            Console.WriteLine("Consonents");
            break;
        }
    }
}