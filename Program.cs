int попытки = 0;

while (попытки < 3)
{
Console.WriteLine(" Enter password: ");
string password = Console.ReadLine();
if (password == "010101")
{
    Console.WriteLine("Welcome Adil, this is your pc");
    break;
}
else
{
    Console.WriteLine("Sorry, you are not allowed to use Adil's pc");
    попытки++;
    Console.WriteLine($"Осталось попытки: {3 - попытки}");
    
}
}