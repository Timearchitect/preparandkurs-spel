class ObjectDemo
{

  public static void Main(string[] args)
  {
    /* 
           Item potion, potion2, sword, shield;

            potion = new Item(20, "HP pots");
            potion2 = new Item(40, "MP pots");
            sword = new Item(150, "Svärd");
            shield = new Item(100, "Bronssköld");  */


    //  index          0         1       2
    //Item[] bag = { potion, potion2, sword, shield };   //längden är 2 
    Item[] bag = {
      new Item(20, "HP pots" , true),   //0
      new Item(40, "MP pots", true),    // 1
      new Item(150, "Svärd", false),    //2
      new Item(100, "Bronssköld",false)  //3
    };
    //längden är 2 
    /*     bag[0].consumable = true;
        bag[1].consumable = true;
     */
    bag[1].SetName("energy pot");

    checkBag();

    while (true)
    {
      Console.WriteLine($"\npick an item from you bag (1-{bag.Length}):");
      char input = (char)Console.ReadKey().Key;
      //int index = input - '0';   //char är en siffra 

      double index = Char.GetNumericValue(input);
      int i = (int)index - 1;        // 
      if (i >= bag.Length)
      {
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine($"\nthe bag only has {bag.Length} items you are selecting {i + 1} and its not valid!!!");
        Console.ResetColor();
        continue;
      }
      Console.WriteLine("\n" + bag[i].GetName() + " selected");
      /*    
           if (input == '1')
              Console.WriteLine("\n" + bag[0].name + " selected");
            if (input == '2')
              Console.WriteLine("\n" + bag[1].name + " selected");
            if (input == '3')
              Console.WriteLine("\n" + bag[2].name + " selected");
            if (input == '4')
              Console.WriteLine("\n" + bag[3].name + " selected"); */
    }

    /*     Console.WriteLine($" item: {potion.name} kostar {potion.price} guld");
        Console.WriteLine($" item: {potion2.name} kostar {potion2.price} guld"); */

    /*     potion.use();
        potion.discard(); */

    void checkBag()
    {
      for (int i = 0; i < bag.Length; i++)
      {
        Console.Beep();
        Console.WriteLine($" item {i} : {bag[i].GetName()} is worth {bag[i].price} guld \n is consumable? {bag[i].isConsumable}");
        if (bag[i].isConsumable)
        {
          Console.ForegroundColor = ConsoleColor.Cyan;
          if (bag[i].usedUp)
            Console.WriteLine("   the item is Empty and used up...");
          else
            Console.WriteLine("   the item is untouched and full :)");
          Console.ResetColor();
        }
        Console.WriteLine();
      }
    }
  }
}


class Item
{
  public int price = 0;
  private string name = "";

  public bool usedUp = false;
  public bool isConsumable = false;

  public Item(int _price, string _name, bool _isConsumable)
  {
    price = _price;
    name = _name;
    isConsumable = _isConsumable;
  }

  public string GetName()
  {
    return name;
  }
  public void SetName(string _name)
  {
    name = _name;
  }

  public void Use()
  {
    Console.WriteLine("item used!!!");
  }
  public void Discard()
  {
    Console.WriteLine("the item was thrown away :( ");
  }

}

class Player
{
  public int health = 100;

}