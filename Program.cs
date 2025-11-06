namespace ConsoleAppOefeningPROCP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const string user = "Admin", password = "password123";
            int tries = 0;

            while (tries < 3)
            {
                Console.Write("gebruikersnaam: ");
                string inputUser = Console.ReadLine();
                Console.Write("Wachtwoord: ");
                string inputPassword = Console.ReadLine();

                if (inputUser == user && inputPassword == password)
                {
                    Console.WriteLine($"welkom, {inputUser}!");
                    return;
                }
                tries++;
                Console.WriteLine($"Foutieve login.\n{3 - tries} pogingen over.");
            }
            Console.WriteLine("Te veel pogingen. Toegang geweigerd.");
        }
    }
}
