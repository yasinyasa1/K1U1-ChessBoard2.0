using System;
using System.Text;
using System.Text.RegularExpressions;

/*
 * AI Tool: Claude Sonnet 4.5 (Anthropic)
 * Question: "How should I document the methods in my chessboard project?"
 * Answer: AI suggested using clear comments to explain the purpose of each method,
 *         its parameters, return values, and the main logic used in the method.
 * My modification: I added XML documentation comments to the methods in this project
 *                  so the code is easier to understand and maintain.
 */

namespace ChessBoardApp
{
    public class Program
    {
        /// <summary>
        /// Starts the chessboard program, reads the board settings, and renders the board.
        /// </summary>
        static void Main(string[] args)
        {
            // Enable Unicode so that chess square symbols can be displayed correctly.
            Console.OutputEncoding = Encoding.Unicode;

            int size = ReadSize();
            (string blackSymbol, string whiteSymbol) = ReadSymbols(args);
            RenderBoard(size, blackSymbol, whiteSymbol);

            Console.WriteLine();
            Console.WriteLine("Klar! Tryck valfri tangent för avsluta.");
            Console.ReadKey(intercept: true);
        }

        /// <summary>
        /// Reads and validates the board size from the keyboard.
        /// The board size must be between 3 and 50.
        /// </summary>
        /// <returns>A valid board size.</returns>
        private static int ReadSize()
        {
            while (true)
            {
                Console.Write("Mata in N (3–50): ");
                string? input = Console.ReadLine();

                // Try to convert the user's input into an integer.
                if (!int.TryParse(input, out int number))
                {
                    Console.WriteLine("Ogiltig sifra, försök igen.");
                    continue;
                }

                // Check that the number is inside the allowed range.
                if (number < 3 || number > 50)
                {
                    Console.WriteLine("Talet måste vara mellan 3 och 50.");
                    continue;
                }

                return number;
            }
        }

        /// <summary>
        /// Gets the black and white square symbols from command-line arguments
        /// or asks the user to enter them interactively.
        /// </summary>
        /// <param name="args">Command-line arguments containing the black and white symbols.</param>
        /// <returns>A tuple containing the black symbol and the white symbol.</returns>
        private static (string black, string white) ReadSymbols(string[] args)
        {
            // Default symbols used when the user does not provide their own symbols.
            string black = "■";
            string white = "□";

            // Show help information when the help flag is used.
            if (args.Length > 0 && (args[0] == "-h" || args[0] == "--help"))
            {
                Console.WriteLine("Användning: app <svart> <vit>");
                Console.WriteLine(@"Exempel:  app ""■"" ""□""   eller   app X O");
                Console.WriteLine("Utan argument får du mata in tecknen i programmet.");
            }

            // Use the first two command-line arguments when both symbols are provided.
            if (args.Length >= 2)
            {
                if (!string.IsNullOrWhiteSpace(args[0])) black = args[0].Trim();
                if (!string.IsNullOrWhiteSpace(args[1])) white = args[1].Trim();
                return (black, white);
            }

            // Otherwise, ask the user for the symbols interactively.
            Console.Write($"Ange tecken för SVART ruta (standard {black}): ");
            string? blackIn = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(blackIn)) black = blackIn.Trim();

            Console.Write($"Ange tecken för VIT ruta (standard {white}): ");
            string? whiteIn = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(whiteIn)) white = whiteIn.Trim();

            return (black, white);
        }

        /// <summary>
        /// Renders an N x N chessboard using the provided black and white symbols.
        /// The expression (row + col) % 2 determines which symbol is used for each square.
        /// </summary>
        /// <param name="size">The number of rows and columns in the board.</param>
        /// <param name="blackSymbol">The symbol used for black squares.</param>
        /// <param name="whiteSymbol">The symbol used for white squares.</param>
        private static void RenderBoard(int size, string blackSymbol, string whiteSymbol)
        {
            var sb = new StringBuilder(capacity: (size + Environment.NewLine.Length) * size);

            Console.WriteLine();
            Console.WriteLine(size);

            // Loop through every row and column to create the board pattern.
            for (int row = 0; row < size; row++)
            {
                for (int col = 0; col < size; col++)
                {
                    // If row + column is even, use the black symbol; otherwise use white.
                    bool isBlack = ((row + col) % 2) == 0;
                    sb.Append(isBlack ? blackSymbol : whiteSymbol);
                }
                sb.AppendLine();
            }

            Console.Write(sb.ToString());
        }
    }
}
