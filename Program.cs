//i makimg a Rpg Battle system with dice rolls and where they can select diffrnt types of classes.
using System.Numerics;
using static System.Net.Mime.MediaTypeNames;

Random rng = new Random();
PlayerStats Player = new PlayerStats(); 
string? PlayerClass1 = "";
int playerHealth = 30;
int enemyHealth;
string passive;
string special;
while (string.IsNullOrWhiteSpace(Player.Name))
{
    Console.WriteLine("Welcome to the RPG Battle System!");
    Console.WriteLine("Please enter your name:");
    string? nameInput = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(nameInput))
    {
        Console.WriteLine("That is not a valid name, please enter a valid name");
    }
    else
    {
        Player.Name = nameInput;
    }
}

while(true)
{
    Console.Clear();
    Console.WriteLine($@"
Hello, {Player.Name}! Let's get started with your adventure.

The Rules are:
- Health is how much damage you can take before you die
- Strength is how much damage you can do
- Agility is how likely you are to dodge an attack
- Intelligence is how powerful your spells are
- Crits happen when you roll a 12 on a 1d12 and deal double damage

Each turn you can:
- Attack
- Defend
- Use a special ability

The enemy will do the same.

Choose your class:
- Rogue
- Warrior
- Mage
- Barbarian

Each class has different stats and a special ability.
Choose wisely!");
 PlayerClass1 = Console.ReadLine();

    switch (PlayerClass1?.ToLower())

    {
        case "rogue":
            Console.WriteLine("You have chosen the Rouge class! You have high agility and can dodge attacks easily.");
            Player.Health = playerHealth;
            Player.Strength = 20;
            Player.Agility = 80;
            Player.Intelligence = 40;
            passive = "escape";
            special = "crit";
            Console.WriteLine($"Your stats - Health: {Player.Health}, Strength: {Player.Strength}, Agility: {Player.Agility}, Intelligence: {Player.Intelligence}");
            Console.WriteLine("As a Rouge, your special is that you you can escape from battle 2 times");
            Console.WriteLine("As a Rouge, your passive is that you need 1 less number to crit to 12 - 11");

            break;
        case "warrior":
            Console.WriteLine("You have chosen the Warrior class! You have high strength and are balanced in other attributes.");
            Player.Health = playerHealth;
            Player.Strength = 60;
            Player.Agility = 40;
            Player.Intelligence = 40;
            passive = "3 less";
            special = "add d6";
            Console.WriteLine($"Your stats - Health: {Player.Health}, Strength: {Player.Strength}, Agility: {Player.Agility}, Intelligence: {Player.Intelligence}");
            Console.WriteLine("As a Warrior, your special is you can add a d6 of damge 3 times");
            Console.WriteLine("As a Warrior, your passive makes it so you take 3 less damage from enemy attacks.");
            break;
        case "mage":
            Console.WriteLine("You have chosen the Mage class! You have high intelligence and can cast powerful spells.");
            playerHealth -= 5; // Mages have less health
            Player.Health = playerHealth;
            Player.Strength = 20;
            Player.Agility = 40;
            Player.Intelligence = 80;
            passive = "int hitpoints";
            special = "fireball";
            Console.WriteLine($"Your stats - Health: {Player.Health}, Strength: {Player.Strength}, Agility: {Player.Agility}, Intelligence: {Player.Intelligence}");
            Console.WriteLine("As a Mage, your special allows you to cast the spell fireball.");
            Console.WriteLine("As a Mage, your passive is Intelligence can be used as hitpoints ");
            break;
        case "barbarian":
            Console.WriteLine("You have chosen the Barbarian class! You have high strength and can do alot of damage.");
            playerHealth += 5; // Barbarians have extra health
            Player.Health = playerHealth;
            Player.Strength = 80;
            Player.Agility = 40;
            Player.Intelligence = 10;
            passive = "revied";
            special = "again";
            Console.WriteLine($"Your stats - Health: {Player.Health}, Strength: {Player.Strength}, Agility: {Player.Agility}, Intelligence: {Player.Intelligence}");
            Console.WriteLine("As a Barbarian, your special is that allows you to roll the dice again. 2 times");
            Console.WriteLine("As a Barbarian, your passive is that allows you to get revied with 50 health back when you die");

            break; 
        default:
            Console.WriteLine("Invalid class selection. Please choose a valid class.");
            continue;                   
    }
    if (PlayerClass1.ToLower() == "rouge" || PlayerClass1.ToLower() == "warrior" || PlayerClass1.ToLower() == "mage" || PlayerClass1.ToLower() == "barbarian")
    {
        break;
    }
}
int count = 0;
Console.WriteLine("to use your special abailty you have to press E");
while (playerHealth > 0 )
{
    Console.ReadLine();
    Console.Clear();
    Console.WriteLine("let the battles start");
    enemyHealth = rng.Next(1, 8);
    Console.WriteLine($"looks like the enemy health is {enemyHealth}");
    Console.WriteLine("lets roll for damage ");
    Console.ReadLine() ;
    int damage = rng.Next(1, 12);
    Console.WriteLine($"looks like you rolled a {damage}");
    Console.ReadLine() ;
    if (damage > enemyHealth)
    {
        Console.WriteLine($"well done you killed the bad guy ");


    }
    else
    {
        int damgedone = damage - enemyHealth;
        damgedone = enemyHealth;
        Console.WriteLine($"looks like the bad guy has {enemyHealth} health left");
        Console.WriteLine("the bad guy is going to roll a d12 for damage");
        Console.ReadLine();
        damage = rng.Next(1, 12);
        damgedone = damage - playerHealth;
        Console.WriteLine($"looks like the bad guy did {damage} to you and you have {playerHealth} remaing");
        
    }

    count++;
    if (count > 3)
    {
        break;
    
    
    }



}
Console.WriteLine("looks like you lost try again if you want ");


class PlayerStats
{
    public string? Name { get; set;}
    public int Health { get; set; }
    public int Strength { get; set; }
    public int Agility { get; set; }
    public int Intelligence { get; set; }
   
}
