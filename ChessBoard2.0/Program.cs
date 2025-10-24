using System;
using System.Text;
using System.Text.RegularExpressions;

namespace ChessBoardApp
{
    public class Program
    {
        static void Main(string[] args)
        {

            Console.OutputEncoding = Encoding.Unicode;

            int size = ReadSize();
            (string blackSymbol, string whiteSymbol) = ReadSymbols(args);
            RenderBoard(size, blackSymbol, whiteSymbol);

            Console.WriteLine();
            Console.WriteLine("Klar! Tryck valfri tangent för avsluta.");
            Console.ReadKey(intercept: true);
        }


        /// Reads an integer N from the keyboard in range [3, 50].

        private static int ReadSize()
        {
            while (true)
            {
                Console.Write("Mata in N (3–50): ");
                string? input = Console.ReadLine();

                if (!int.TryParse(input, out int number))
                {
                    Console.WriteLine("Ogiltig sifra, försök igen.");
                    continue;
                }

                if (number < 3 || number > 50)
                {
                    Console.WriteLine("Talet måste vara mellan 3 och 50.");
                    continue;
                }

                return number;
            }
        }



        /// Gets symbols for (black, white) from program args or interactively.
        /// Args format: <black> <white>. Empty → defaults (■ □). (use defaults if blank)

        private static (string black, string white) ReadSymbols(string[] args)
        {
            string black = "■";
            string white = "□";

            // Help flag (Swedish output permitted)
            if (args.Length > 0 && (args[0] == "-h" || args[0] == "--help"))
            {
                Console.WriteLine("Användning: app <svart> <vit>");
                Console.WriteLine(@"Exempel:  app ""■"" ""□""   eller   app X O");
                Console.WriteLine("Utan argument får du mata in tecknen i programmet.");
            }

            if (args.Length >= 2)
            {

                if (!string.IsNullOrWhiteSpace(args[0])) black = args[0].Trim();
                if (!string.IsNullOrWhiteSpace(args[1])) white = args[1].Trim();
                return (black, white);
            }


            Console.Write($"Ange tecken för SVART ruta (standard {black}): ");
            string? blackIn = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(blackIn)) black = blackIn.Trim();

            Console.Write($"Ange tecken för VIT ruta (standard {white}): ");
            string? whiteIn = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(whiteIn)) white = whiteIn.Trim();

            return (black, white);
        }


        ///  A N x N chessboard using provided symbols.
        /// Uses (row + col) % 2 to alternate cells.
        private static void RenderBoard(int size, string blackSymbol, string whiteSymbol)
        {
            var sb = new StringBuilder(capacity: (size + Environment.NewLine.Length) * size);

            Console.WriteLine();
            Console.WriteLine(size);

            for (int row = 0; row < size; row++)
            {
                for (int col = 0; col < size; col++)
                {
                    bool isBlack = ((row + col) % 2) == 0;
                    sb.Append(isBlack ? blackSymbol : whiteSymbol);
                }
                sb.AppendLine();
            }

            Console.Write(sb.ToString());
        }
    }
}
