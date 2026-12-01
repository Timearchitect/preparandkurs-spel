class Object
{

  public static void Main(string[] args)
  {

    Bow bow = new Bow(123);
    Console.WriteLine(bow.name + " has " + bow.damage + " damage");
    Weapon gun = new Weapon();  // instansiera


    Weapon[] weaponHolster = new Weapon[3];
    weaponHolster[1] = bow;
    weaponHolster[2] = bow;
    while (true)
    {
      char input = (char)Console.ReadKey().Key;
      Console.WriteLine(input);
      if (input == '1')
      {
        Console.WriteLine($@"-- weapon 1 picked-- {weaponHolster[1].name}");
      }
      if (input == '2')
      {
        Console.WriteLine($@"-- weapon 2 picked-- {weaponHolster[2].name}");
      }
      if (input == ' ')
      {
        Console.WriteLine($@"--end--");
        break;
      }

    }





  }

}





class Weapon
{
  public string name = "Lucky revolver";
  string sound = "whoosh";
  public double damage = 1;
  public int cost = 100;

  public Weapon()
  {
    Console.Write("a weapon is made:");
  }
  public void attack()
  {

  }

}

class Bow : Weapon
{
  int arrow = 12;

  public Bow(double dmg) : base()
  {
    Console.Write(" Bow!\n");
    base.name = "Cupids bow";
    base.damage = dmg;
  }
  void shoot()
  {

  }
}