using Microsoft.VisualBasic.CompilerServices;

namespace Oppgave315i;

class Program

{
    static readonly Random Random = new Random();

    static void ShowHelpText()
    {
        //push commit tes 
        Console.WriteLine("PasswordGenerator");
        Console.WriteLine("Options:");
        Console.WriteLine("- l = liten bokstav");
        Console.WriteLine("- L = stor bokstav");
        Console.WriteLine("- d = siffer");
        Console.WriteLine("- s = spesialtegn (!\"#¤%&/(){}[]");
        Console.WriteLine("Eksempel: PasswordGenerator 14 lLssdd");
        Console.WriteLine("    betyr");
        Console.WriteLine("        Min. 1 liten bokstav");
        Console.WriteLine("        Min. 1 1 stor bokstav");
        Console.WriteLine("        Min. 2 spesialtegn");
        Console.WriteLine("        Min. 2 sifre");
        Console.WriteLine("        Lengde på passordet skal være 14");
    }

    static bool isValid(string[] args)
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

    static void Main()
    {
        string input = Console.ReadLine();

        //konverterer input til en array
        string[] call = input.Split(" ");
        
        //fjerner første index fra array
        string[] args = call[1..];
        
        if (!isValid(args))
        {
            ShowHelpText();
        }
        else
        {
            passwordGenerator(args);
        }

        //if (call.Length < 3)
        //{
        //    ShowHelpText();
        //}
        //if (isValid(args))
        //{
        //    passwordGenerator(args);
        //}
        //Console.WriteLine(call.Length);
    }
    
    
    static string password = "";   
    static void passwordGenerator(string[] args)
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
                    writeRandomLowerCaseLetter();
                    break;

                case 'L':
                    writeRandomUpperCaseLetter();
                    break;

                case 'd':
                    writeRandomDigit();
                    break;

                case 's':
                    writeRandomSpecialCharacter();
                    break;
            }

            pattern = pattern[..^1];
        }
        Console.WriteLine(password);
        
        void writeRandomLowerCaseLetter()
        {
            password += "x";
        }
        void writeRandomUpperCaseLetter()
        {
            password += "Z";
        }
        void writeRandomDigit()
        {
            password += "5";
        }
        void writeRandomSpecialCharacter()
        {
            password += "!";
        }

    }

}
