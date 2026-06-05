//i makimg a Rpg Battle system with dice rolls and where they can select diffrnt types of classes.
using System.Numerics;
using static System.Net.Mime.MediaTypeNames;

Random rng = new Random();
PlayerStats Player = new PlayerStats(); 
string? PlayerClass1 = "";
int playerHealth = 30;
int enemyHealth;
int damage;
int baddamage;
int useses = 2;
bool defend = false;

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

    switch (PlayerClass1.ToLower())

    {
        case "rogue":
            Console.WriteLine("You have chosen the Rogue class! You have high agility and can dodge attacks easily.");
            Player.Health = playerHealth;
            Player.Strength = 20;
            Player.Agility = 80;
            Player.Intelligence = 40;
            Console.WriteLine($"your special ability to escape from battle!  {useses} times");

            DisplayStats();
           UsePassiveAbility();

            break;
        case "warrior":
            Console.WriteLine("You have chosen the Warrior class! You have high strength and are balanced in other attributes.");
            Player.Health = playerHealth;
            Player.Strength = 60;
            Player.Agility = 40;
            Player.Intelligence = 40;
            Console.WriteLine("your special ability to add a d6 of damage 4 times!");

            DisplayStats();
            UsePassiveAbility();
            break;
        case "mage":
            Console.WriteLine("You have chosen the Mage class! You have high intelligence and can cast powerful spells.");
            playerHealth -= 5; // Mages have less health
            Player.Health = playerHealth;
            Player.Strength = 20;
            Player.Agility = 40;
            Player.Intelligence = 80;
            Console.WriteLine($"your special ability to cast fireball that does 15 damage! {useses} times");
            DisplayStats();
            UsePassiveAbility();
            break;
        case "barbarian":
            Console.WriteLine("You have chosen the Barbarian class! You have high strength and can do alot of damage.");
            playerHealth += 5; // Barbarians have extra health
            Player.Health = playerHealth;
            Player.Strength = 80;
            Player.Agility = 40;
            Player.Intelligence = 10;
            useses = 4;
            Console.WriteLine($"your special ability to roll the dice again! {useses} times per battle");
            DisplayStats();
           UsePassiveAbility();

            break; 
        default:
            Console.WriteLine("Invalid class selection. Please choose a valid class.");
            break;

           
    }
    if (PlayerClass1.ToLower() == "rogue" || PlayerClass1.ToLower() == "warrior" || PlayerClass1.ToLower() == "mage" || PlayerClass1.ToLower() == "barbarian")
    {
        break;
    }
}
int count = 0;
Console.WriteLine("to use your special abailty you have to press E");
Console.WriteLine("to defend you have to press D");
Console.WriteLine("to see your stats you have to press S");
Console.WriteLine("To Attack you have to press A");


while (playerHealth > 0 )
{
    if (count == 3)
    {
        Console.WriteLine("looks the ememeys are going to get harder");
    }
    damage = 0;
    Console.ReadLine();
    Console.Clear();
    Console.WriteLine("let the battles start");
    enemyHealth = rng.Next(1, 8);
    Console.WriteLine($"looks like the enemy health is {enemyHealth}");
    ConsoleKeyInfo key = Console.ReadKey();
    battlesytem(key);
        if (key.Key == ConsoleKey.E)
        {

            UseSpecialAbility();
        Console.ReadLine();
    }

        if ( damage >= enemyHealth)
    {
        Console.WriteLine($"well done you killed the bad guy ");
        count++;
    }
    else
    {
        enemyHealth -= damage;
        Console.WriteLine($"looks like the bad guy has {enemyHealth} health left");
        Console.WriteLine("the bad guy is going to roll a d12 for damage");
        Console.ReadLine();
        BaddieAttack();
        if(PlayerClass1.ToLower() == "warrior")
        {
            baddamage -= 3;
        }
        playerHealth -= baddamage;
        Console.WriteLine($"looks like the bad guy did {baddamage} to you and you have {playerHealth} remaing");
        count++;
    }
    
}

Console.WriteLine("looks like you lost try again if you want ");

void DisplayStats()
{
    Console.WriteLine($"Your stats - Health: {Player.Health}, Strength: {Player.Strength}, Agility: {Player.Agility}, Intelligence: {Player.Intelligence}");
}

void UseSpecialAbility()
{
    if (useses > 0 )
    {
        switch (PlayerClass1?.ToLower())
        {

            case "rogue":
                count++;
                break;
            case "warrior":
                int Wdamage = rng.Next(1, 6);
                damage += Wdamage;
                break;
            case "mage":
                int Fdamage = 15;
                damage = Fdamage;
                break;
            case "barbarian":
                Console.WriteLine($"your special ability to roll the dice again! {useses} times per battle");
                int newdamage = rng.Next(1, 12);
                if (newdamage > damage)
                {
                    damage = newdamage;
                }

                break;
        }
        useses--;
    }
    else 
    {        
        Console.WriteLine("you have used all of your special ability uses for this battle");
    }
}
void UsePassiveAbility()
{
    switch (PlayerClass1?.ToLower())
    {
        case "rogue":
            Console.WriteLine("Your passive ability allows you to crit on a roll of 11 or higher!");
            break;
        case "warrior":
            Console.WriteLine("Your passive ability reduces damage taken by 3!");
            break;
        case "mage":
            Console.WriteLine("Your passive ability allows you to never roll a 1!");
            break;
        case "barbarian":
            Console.WriteLine("Your passive ability allows you to revive with half of your health when you die!");
            break;
    }
}
int Attack(int damage1)
{
    Console.WriteLine("You attack the enemy!");
    damage1 = rng.Next(1, 12);
    if (PlayerClass1.ToLower() == "mage" && damage1 == 1)
    {
        damage1 = 2; // Mages never roll a 1
    }
    damage1 = Crit(damage1);
    Console.WriteLine($"You rolled a {damage1} for damage!");
    damage += damage1;
    return damage1;
}
void BaddieAttack()
{
    Console.WriteLine("The enemy attacks you!");
    baddamage = rng.Next(1, 12);
    if(defend == true)
    {
        baddamage /= 2;
        defend = false;
       
    }
    baddamage = Crit(baddamage);
    Console.WriteLine($"The enemy rolled a {baddamage} for damage!");

}
int Crit(int damage)
{
    int crit2 = 12;
    if (PlayerClass1?.ToLower() == "rogue")
    {
        crit2 = 11;
    }
    
    if (damage == crit2)
    {
      Console.WriteLine("Critical hit! deal double damage!");
      return damage * 2;
    }
   return damage;
    
}

 void battlesytem (ConsoleKeyInfo key)

{
    do
    {
        if (key.Key == ConsoleKey.S)
        {
            DisplayStats();
            key = Console.ReadKey();
            continue;
        }

        Console.WriteLine("please press E to use your special ability, D to defend, or S to see your stats.Or A to attack");
        key = Console.ReadKey();

        switch (key.Key)
        {
            case ConsoleKey.E:
                UseSpecialAbility();
                Console.ReadLine();
                break;

            case ConsoleKey.D:
                defend= true;
                Console.WriteLine("You defend against the next attack, reducing damage taken by half!");
                Console.ReadLine();
                break;

            case ConsoleKey.S:
                DisplayStats();
                break;

            case ConsoleKey.A:
                Attack(damage);
                Console.ReadLine();
                break;
        }
    }
    while (key.Key != ConsoleKey.E && key.Key != ConsoleKey.D && key.Key != ConsoleKey.A);

}
 

class PlayerStats
{
    public string? Name { get; set;}
    public int Health { get; set; }
    public int Strength { get; set; }
    public int Agility { get; set; }
    public int Intelligence { get; set; }
   
}

