// See https://aka.ms/new-console-template for more information
/*for(int i = 1; i<= 100;i++ )
{
    if((i % 3 == 0) && (i % 5 == 0)) Console.WriteLine(i + " FizzBuzz");
    else if (i % 3 == 0) Console.WriteLine(i + " Fizz");
    else if (i % 5 == 0) Console.WriteLine(i + " Buzz");
    else  Console.WriteLine(i);
}*/

/*Random random = new Random();
int current = random.Next(1, 11);
do
{
    current = random.Next(1, 11);

    if (current >= 8) continue;

    Console.WriteLine(current);
} while (current != 7);
*/
/*while (current >= 3)
{
    Console.WriteLine(current);
    current = random.Next(1, 11);
}
Console.WriteLine($"Last number: {current}");*/

//Heroe - Monster battle
/*
int saludHeroe = 10;
int saludMonster = 10;
Random rand = new Random();
int daño = 0;
do
{
    if (saludMonster > 0 && saludHeroe > 0)
    {
        daño = rand.Next(1, 10);
        saludMonster = saludMonster - daño;
        Console.WriteLine("El monstruo ha sufrido " + daño + " de daño, su vida actual es: " + saludMonster);
    }
    if (saludMonster > 0 && saludHeroe > 0)     
     {
        daño = rand.Next(1, 10);
        saludHeroe = saludHeroe - daño;
        Console.WriteLine("El heroe ha sufrido " + daño + " de daño, su vida actual es: " + saludHeroe);
    }

} 
while (saludHeroe > 0 && saludMonster > 0);
if (saludHeroe <= 0)  
    Console.WriteLine("Monster wins!");
else  
    Console.WriteLine("Heroe wins!");

int hero = 10;
int monster = 10;

Random dice = new Random();

do
{
    int roll = dice.Next(1, 11);
    monster -= roll;
    Console.WriteLine($"Monster was damaged and lost {roll} health and now has {monster} health.");

    if (monster <= 0) continue;

    roll = dice.Next(1, 11);
    hero -= roll;
    Console.WriteLine($"Hero was damaged and lost {roll} health and now has {hero} health.");

} while (hero > 0 && monster > 0);

Console.WriteLine(hero > monster ? "Hero wins!" : "Monster wins!");*/

/*string? readResult;
bool validEntry = false;
Console.WriteLine("Enter a string containing at least three characters:");
do
{
    readResult = Console.ReadLine();
    if (readResult != null)
    {
        if (readResult.Length >= 3)
        {
            validEntry = true;
        }
        else
        {
            Console.WriteLine("Your input is invalid, please try again.");
        }
    }
} while (validEntry == false);*/

/*string? readResult;
int numericValue = 0;
bool validNumber = false;
Console.WriteLine("Enter a valid number:");
do
{
    readResult = Console.ReadLine();
    if (readResult != null)
    {
        validNumber = int.TryParse(readResult, out numericValue);
        if (validNumber == false)
        {
            Console.WriteLine("Your input is invalid, please try again.");
        }else
        {
            numericValue = int.Parse(readResult);
            if ((numericValue < 5) || (numericValue >10))
                Console.WriteLine("El número no está en rango");
        }
    }
} while ((validNumber == false) || ((numericValue < 5) || (numericValue >10)));
Console.WriteLine($"Your input is {numericValue}");*/

string? readResult;
bool validEntry = false;

Console.WriteLine("Enter a valid string:");
do
{
    readResult = Console.ReadLine();
    if (readResult != null)
    {
        readResult = readResult.ToLower();
        if(!(readResult.Equals("administrator") || readResult.Equals("manager") || readResult.Equals("user")))
        {
            Console.WriteLine("Your input is invalid, please try again.");
        }else
        {
            validEntry = true;
        }
       
    }
} while ((validEntry == false));
Console.WriteLine($"Your input is {readResult}");