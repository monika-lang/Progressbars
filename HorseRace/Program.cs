namespace HorseRace
{
    internal class Program
    {
        protected static int origRow;
        protected static int origCol;

        protected static volatile List<string> winners = new List<string>();

        protected static void WriteAt(string s, int x, int y)
        {
            try
            {
                Console.SetCursorPosition(origCol + x, origRow + y);
                Console.Write(s);
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.Clear();
                Console.WriteLine(e.Message);
            }
        }

        public static async void Horse(int row, string name)
        {
            Random r = new Random(Guid.NewGuid().GetHashCode());
            List<ConsoleColor> colors = Enum.GetValues<ConsoleColor>().ToList();
            List<ConsoleColor> imp_colors = new List<ConsoleColor>();

            foreach (ConsoleColor color in colors)
            {
                if (color != ConsoleColor.Black)
                {
                    imp_colors.Add(color);
                }
            }
            int baseDelay = r.Next(50, 400);
            ConsoleColor random_color = imp_colors[r.Next(0, imp_colors.Count)];

            int width = 50;
            lock (Console.Out)
                Console.ForegroundColor = ConsoleColor.White;
                WriteAt($"{name}", width + 7, row);

            for (int percent = 0; percent <= 100; percent++)
                {
                    int progress = percent * width / 100;

                    lock (Console.Out)
                    {
                        Console.BackgroundColor = random_color;

                        for (int j = 0; j < progress; j++)
                            WriteAt(" ", j, row);

                        Console.ForegroundColor = random_color;
                        Console.BackgroundColor = ConsoleColor.Black;
                        WriteAt($"{percent}%", width, row);
                    }
                    Thread.Sleep(baseDelay);
                }

            winners.Add(name);

        }



        static void Main(string[] args)
        {
            Console.WriteLine(@"
HORSE RACE                
                   Press Enter to start");

            while (true)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Enter) {
                        break;
                    }
                }
            }

            Console.Clear();
            origRow = Console.CursorTop;
            origCol = Console.CursorLeft;

            List<Task> tasks = new List<Task>();
            List<string> names = new List<string>
            {
                "Spirit","Shadowfax","Apollo","Willow","Blaze"
            };
            Console.Clear();
            int number = 1;
            for (int i = 0; i < names.Count; i++)
            {
                tasks.Add(Task.Run(async () => Horse(number, names[i])));
                Thread.Sleep(100);
                number++;
            }
            bool running = true;

            Task.WaitAll(tasks.ToArray());
            Console.SetCursorPosition(0, 2 + names.Count);
            Console.ResetColor();
            Console.WriteLine(@$"
Results:
1st: {winners[0]}
2nd: {winners[1]}
3rd: {winners[2]}
4th: {winners[3]}
5th: {winners[4]}");
            Console.ResetColor();
        }
    }
}
