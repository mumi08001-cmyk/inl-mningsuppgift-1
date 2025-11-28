using System;
namespace inlämningsuppgift_1;
class program
{
    static void Main(string[] args)
    {
        Console.WriteLine("hur gammal är du");
        int gammal = int.Parse(Console.ReadLine());
        if (gammal >=16 && gammal <=19)
            Console.WriteLine(" du får vara med på tävlingen");
        

        else if (gammal < 16)

            Console.WriteLine(" du får inte vara med på tävlingen");
    
        else if (gammal > 19)
        
            Console.WriteLine("du år för gammal");
        
    }
}
