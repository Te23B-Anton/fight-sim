
Fight();

static void Fight()
{

    int p1Hp = 100;
    int p2Hp = 100;

    string p1Name ="";

    while (p1Name == "")
    {
        Console.WriteLine("Vad heter du?");
        p1Name = Console.ReadLine();

    }

    string p2Name = "Ronaldo";

    Thread.Sleep(10);

    while (p1Hp > 0 && p2Hp > 0)
    {
        Console.Clear();
        Console.WriteLine($"{p1Name}: {p1Hp} hp");
        Console.WriteLine($"{p2Name}: {p2Hp} hp");


        





        int p1dmg = Random.Shared.Next(10, 25); // alex slår calin
        int p2dmg = Random.Shared.Next(10, 25); // calin slår alex

        p2Hp -= p1dmg;
        p1Hp -= p2dmg;

        Thread.Sleep(200);

        Console.WriteLine($"{p1Name} gjorde {p1dmg} dmg på {p2Name}");
        Console.WriteLine($"{p2Name} gjorde {p2dmg} dmg på {p1Name}");

        Console.ReadLine();

    }

    Console.Clear();
    
    if (p1Hp <= 0 && p2Hp <= 0)
    {
        Console.WriteLine("ovagjort!");
    }

    else if (p1Hp <= 0)
    {
        Console.WriteLine($"{p2Name} vann!");
    }

    else
    {
        Console.WriteLine($"{p1Name} vann!");
    }


    Console.ReadLine();
}