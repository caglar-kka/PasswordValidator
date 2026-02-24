namespace Password
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var validator = new PasswordValidator();

            while (true)
            {
                Console.Write("Passwort eingeben: ");
                string input = Console.ReadLine();

                try
                {
                    validator.ValidatePassword(input);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Passwort ist gültig.");
                    Console.ResetColor();
                    break; // Schleife verlassen
                }
                catch (PasswordException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Das Passwort ist ungültig:");
                    Console.ResetColor();

                    // Alle Fehler einzeln anzeigen
                    foreach (var error in ex.Errors)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine(" - " + error);
                        Console.ResetColor();
                    }

                    Console.WriteLine();
                    // keine Pause → sofort neue Eingabe möglich
                }
            }
        }
    }
}