using Microsoft.VisualBasic.CompilerServices;

namespace Oppgave315i;

class Program

{
    static readonly Random Random = new Random();

    static void Main(string[] args)
    {
        if (!IsValid(args))
        {
            ShowHelpText();
            return;
        }

        Console.Write("Password: ");
        PasswordGenerator(args);
    }
    
    
    static void PasswordGenerator(string[] args)
    {
        //Console.WriteLine(length);
        //Console.WriteLine(options);
        
        string pattern = args[1];
        //konverterer første index i args til integer
        int totalLength = int.Parse(args[0]);

        //sørger for at lengden til pattern er samme som ønsket lengde på passord
        for(int i = pattern.Length;i < totalLength;i++)
        {
            pattern += "l";
        }

        while(pattern.Length>0){
            switch (pattern[^1])
            {
                case 'l':
                    WriteRandomLowerCaseLetter();
                    break;

                case 'L':
                    WriteRandomUpperCaseLetter();
                    break;

                case 'd':
                    WriteRandomDigit();
                    break;

                case 's':
                    WriteRandomSpecialCharacter();
                    break;
            }

            pattern = pattern[..^1];
        }
        Console.WriteLine();

    }
    
    static void WriteRandomLowerCaseLetter()
    {
        Console.Write(GetRandomLetter('a', 'z'));
    }
    static void WriteRandomUpperCaseLetter()
    {
        Console.Write(GetRandomLetter('A', 'Z'));
    }
        
    // Random.Next(5,15) til å fullføre WriteRandomDigit()
    static void WriteRandomDigit()
    {
        //password += "5";
        int digit = Random.Next(0, 10);
        Console.Write(digit);
    }
    static void WriteRandomSpecialCharacter()
    {
        string spesialtegn = "!\"#¤%&/(){}[]";
        int index = Random.Next(0, spesialtegn.Length);
        Console.Write(spesialtegn[index]);
    }

    static char GetRandomLetter(char min, char max)
    {
        return (char)Random.Next(min, max);
    }

    static void ShowHelpText()
    {
        //push commit test
        Console.WriteLine("PasswordGenerator");
        Console.WriteLine("Options:");
        Console.WriteLine("- l = liten bokstav");
        Console.WriteLine("- L = stor bokstav");
        Console.WriteLine("- d = siffer");
        Console.WriteLine("- s = spesialtegn !\"#¤%&/(){}[]");
        Console.WriteLine("Eksempel: PasswordGenerator 14 lLssdd");
        Console.WriteLine("    betyr");
        Console.WriteLine("        Min. 1 liten bokstav");
        Console.WriteLine("        Min. 1 1 stor bokstav");
        Console.WriteLine("        Min. 2 spesialtegn");
        Console.WriteLine("        Min. 2 sifre");
        Console.WriteLine("        Lengde på passordet skal være 14");
    }

    static bool IsValid(string[] args)
    {
        if (args.Length != 2)
            return false;

        foreach (var c in args[0])
        {
            if (!char.IsDigit(c))
                return false;
        }

        foreach (var c in args[1])
        {
            if (c != 'l' && c != 'L' && c != 'd' && c != 's')
                return false;
        }

        return true;

    }

    //string input = Console.ReadLine();

    //konverterer input til en array
    //string[] call = input.Split(" ");

    //fjerner første index fra array
    //string[] args = call[1..];

    //if (call.Length < 3)
    //{
    //    ShowHelpText();
    //}
    //if (IsValid(args))
    //{
    //    PasswordGenerator(args);
    //}
    //Console.WriteLine(call.Length);

}

