using GuessTheNumber;

class Programm
{
    static void Main(string[] args)
    {
        Console.WriteLine("Choose who will guess: you or the machine(enter 1 or 2)");
        int choose = int.Parse(Console.ReadLine()!);
        bool choosing = (choose == 1 || choose == 2);
        while (!choosing)
        {
            Console.WriteLine("enter 1 or 2");
            choose = int.Parse(Console.ReadLine()!);
            choosing = (choose == 1 || choose == 2);
        }
        if (choose == 1)
        {
            GuessNumberGame game = new GuessNumberGame(guessingPlayer: GuessingPlayer.Human);
            game.Start();
        }
        else
        {
            GuessNumberGame game = new GuessNumberGame(guessingPlayer: GuessingPlayer.Machine);
            game.Start();
        }

        Console.ReadLine();
    }
}
