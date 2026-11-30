class Arrayer
{
  public static void Main()
  {

    // Arrayer koncept 4)
    // grupp med variablar med siffor för att hålla reda på vilket värde man pekar på
    //    index           0       1     2
    int[] intArray = { 999, 88, -500 };
    string[] sarray = { "Alrik", "Tommy", "Amy" };


    //    index                          0  1  
    string[] sarray2 = new string[2];  //{  ,   }
    int[] intArray2 = new int[2];    //{  ,   }
    sarray2[1] = "hello";
    intArray2[1] = 333;
    Console.WriteLine(sarray[0] + intArray[2]);
    Console.WriteLine(sarray2[1] + intArray2[1]);
    Console.WriteLine(123);

    Console.Clear();
    string[] blackList = { "henrik", "eva", "mia", "mia" };
    for (int i = 0; i < blackList.Length; i++)
    {
      blackList[i] = blackList[i].ToLower();
    }

    Console.WriteLine($"i vår banlista för klubben så har vi {blackList.Length} personer som ej få komma in");
    Console.WriteLine("sök igenom banlistan:");

    String name = Console.ReadLine();             //läser input
    name = name.ToLower();                        // lowercasear all text
    Console.WriteLine(blackList.Contains(name));  // letar upp en matchning
    Console.WriteLine(blackList.IndexOf(name));   // 
    Console.WriteLine(blackList.GetValue(0) + blackList[0]); //GetValue /getIndex


    Array.Reverse(blackList);         //reverse
    Array.Resize(ref blackList, 5);   // ändrar längden så att den har mer index än initialized
    Console.WriteLine(blackList.Length);
    blackList[4] = "hejsan";
    Array.Fill(blackList, "ALRIK");   // fyll den med "ALRIK"  //
    Array.Sort(blackList);            // sortera arrayen
    //Array.Clear(blackList);         // clear hela arrayen
    Console.WriteLine(blackList[0] + " " + blackList[1] + " " + blackList[2] + " " + blackList[3] + " " + blackList[4]);

    //öka en variabel utan att manuelt assigna olika värden
    int i = 0;
    i = i + 1;
    i += 1;
    i++;

    //minska värdet med 1
    i = i - 1;
    i -= 1;
    i--;

    //dubbla värdet 
    i = i * 2;
    i *= 2;

    //halvera värdet
    i = i / 2;
    i /= 2;

    //if är lik while loop i syntax
    /*     if (false)
      {

      } */
    int count = 10;
    while (count < 3)
    {
      count += 1;
      Console.WriteLine("while loop:" + count);
    }
    Console.Clear();

    //do while loopar  koncept 5)

    int c2 = -3;
    do
    {
      Console.WriteLine("DO while loop:" + c2);
      //c = c + 1;
      //c += 1;
      //c ++;
      c2 -= 1;
    }
    while (c2 >= 0);


    int c = 10;
    while (c >= 0)
    {
      c -= 1;
      if (c == 5 || c == 3) continue; // fortsätt
      Console.WriteLine("while loop!!!!:" + c);
    }

    for (int i = 10; i >= 0; i -= 1)
    {
      Console.WriteLine("for loop:" + i);
      break;  // avbryt hela loopen
    }

    string[] blackList2 = { "henrik", "eva" };

    for (int i = 0; i < blackList2.Length; i++)
    {
      Console.WriteLine("blackList " + i + " " + blackList2[i]);
    }


    int index = 0;
    foreach (string x in blackList2)
    {
      Console.WriteLine("blackList each " + index + " " + x);
      index++;
    }



  }
}