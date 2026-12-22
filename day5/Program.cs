Character Hero1 = new Character();
Hero1.Name = "arjun";
Character Hero2 = new Character();
Hero2.Name = "maya";


Console.WriteLine($"{Hero1.Name} - HP: {Hero1.Health}");

Console.WriteLine($"{Hero2.Name} - HP: {Hero2.Health}");

Character Hero1 = new Character("arjun");
Console.WriteLine($"{Hero1.Name} joined HP: {Hero1.Health}");
/// before replace this line 

//public int Health = 100;

Character hero = new Character { "arjun"};
hero.TakeDamage(20);
Console.WriteLine(hero.Health);
