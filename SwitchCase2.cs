using System;

class SwitchCase2
{
    public static void Sc2()
    {
        int age = 9;
        String gender = "male";
        switch(age)
        {
            case 10:
                switch(gender)
                {
                    case "male":
                            Console.WriteLine("age is 10 and gender is male");
                            break;
                        default:
                            Console.WriteLine("age is 10 and gender is female");
                            break;
                }
                break;
            default:
                Console.WriteLine("Other age");
                break;
        }
    } 
}