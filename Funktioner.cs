using System.Diagnostics;
using System.Net.WebSockets;

class Funktioner
{



  public static void Main(string[] args)
  {
    Console.Clear();

    bool debugMode = Boolean.Parse(args[0]);
    //bool debugMode = args[0] == "debug";
    Console.WriteLine(debugMode);
    if (debugMode) Console.WriteLine("Debug MODE!!!!!");

    Console.WriteLine("test");
    // function är en grupp med koder som man referer tillbaka för att ej upprepa sig själv
    Console.WriteLine(args[0]);

    foreach (string ord in args)
      Console.Write(ord + " ");
    Console.WriteLine();

    // namnkonvention camelcase
    int evaJohansson = 5; //deklarerar en variabel

    // snakecase
    string carl_felix = " 5"; //deklarerar en variabel

    int antalKallelse = 0;

    // PascalCase
    void AlrikHe() //skapa funktionen,  definerar en -> metod <- /funktion
    {
      string test = "hejsan";

      test += "!! , ";
      Console.Write($" ---- {test} Jag heter Alrik!! ----");

      antalKallelse++;
      Console.WriteLine(" antal kallat:" + antalKallelse);
      // + alla varor
      // calc % moms
      // clac frakt if över en gräns 500?
      // konkat kr $£ valuta
    }

    AlrikHe(); // kör, kalla / anropa / invokera (call/invoke)
    AlrikHe(); // kör, kalla / anropa / invokera (call/invoke)
    AlrikHe(); // kör, kalla / anropa / invokera (call/invoke)

    //       funktion  ( parameter , parameter ) 
    void addition(int tal1, int tal2)
    {
      string test = "hejsan";
      // int tal1 = 1, tal2 = 2;
      Console.WriteLine(tal1 + tal2);
    }
    //        argument  
    addition(1, 2);
    addition(3, 5);

    decimal subtracktion(int tal1, int tal2)
    {
      if (1 > 2)
      {
        Console.WriteLine(123);
        return tal1 - tal2;
      }
      else
      {
        Console.WriteLine(123);
        return -1;
      }
    }


    string greeting()
    {
      return "tjenare!" + " jag heter Ibrahim";
    }

    /*     string text = "";
        text = greeting();
        Console.WriteLine(  text ); */

    Console.WriteLine(greeting());
    Console.WriteLine(subtracktion(100, 2));

    /*     if (true)
        {
          int hello = 888;      
          Console.WriteLine(hello);
        }

        for (int i = 0; i < 3; i++)
        {
          bool isHappy = false;
          Console.WriteLine(isHappy);
        }
          Console.WriteLine(isHappy);
          Console.WriteLine(hello); */

    // färger och font style ^-^
    Console.ForegroundColor = ConsoleColor.Red;
    Console.BackgroundColor = ConsoleColor.Blue;
    Console.WriteLine("\u001b[1m hejsan!!");
    Console.Write("\u001b[0m");
    Console.WriteLine("\u001b[3m tejnare");
    Console.ResetColor();



  }
}