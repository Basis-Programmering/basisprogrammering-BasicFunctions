namespace basisprogrammering_BasicFunctions
{
    internal class Program
    {
        static string savedText ="";

        static void Main(string[] args)
        {
            // 1. Funktion der skriver en forudbestemt tekst
            WriteFixedText();

            // 2. Funktion der skriver en tekst givet som parameter
            WriteText("Hello from parameter!");

            // 3. Funktion der returnerer en værdi
            string result = GetMessageThatSavesToAVariable("Fancy text");
            Console.WriteLine("Returneret værdi: " + result);
            Console.WriteLine("value updated by function: " + savedText);

            // 4. Regnefunktioner
            Console.WriteLine("2 + 3 = " + Add(2, 3));
            Console.WriteLine("10 - 4 = " + Subtract(10, 4));
            Console.WriteLine("6 * 7 = " + Multiply(6, 7));
            Console.WriteLine("20 / 5 = " + Divide(20, 5));

            // 5. Funktion med udtryk (X + B * 10) / Y
            int x = 5;
            int b = 2;
            int y = 3;
            int expressionResult = CalculateExpression(x, b, y);
            Console.WriteLine($"( {x} + {b} * 10 ) / {y} = {expressionResult}");
            
        }

        static void WriteFixedText()
        {
            Console.WriteLine("Aloha");
        }

        static void WriteText(string text)
        {
            Console.WriteLine(text);
        }

        static string GetMessageThatSavesToAVariable(string text)
        {
            savedText = text;
            return savedText;
        }

        /// <summary>
        /// Adds two integers.
        /// </summary>
        /// <returns>Sum of a and b</returns>
        static int Add(int a, int b) { return a + b; }

        /// <summary>
        /// Adds two floats.
        /// </summary>
        /// <returns>Sum of a and b</returns>
        static float Add(float a, float b) { return a + b; }

        /// <summary>
        /// Adds two doubles.
        /// </summary>
        /// <returns>Sum of a and b</returns>
        static double Add(double a, double b) { return a + b; }

        /// <summary>
        /// Subtracts one integer from another.
        /// </summary>
        /// <returns>Difference of a and b</returns>
        static int Subtract(int a, int b) { return a - b; }

        /// <summary>
        /// Subtracts one float from another.
        /// </summary>
        /// <returns>Difference of a and b</returns>
        static float Subtract(float a, float b) { return a - b; }

        /// <summary>
        /// Subtracts one double from another.
        /// </summary>
        /// <returns>Difference of a and b</returns>
        static double Subtract(double a, double b) { return a - b; }

        /// <summary>
        /// Multiplies two integers.
        /// </summary>
        /// <returns>Product of a and b</returns>
        static int Multiply(int a, int b) { return a * b; }

        /// <summary>
        /// Multiplies two floats.
        /// </summary>
        /// <returns>Product of a and b</returns>
        static float Multiply(float a, float b) { return a * b; }

        /// <summary>
        /// Multiplies two doubles.
        /// </summary>
        /// <returns>Product of a and b</returns>
        static double Multiply(double a, double b) { return a * b; }

        /// <summary>
        /// Divides one integer by another (integer division).
        /// </summary>
        /// <returns>Quotient of a divided by b</returns>
        static int Divide(int a, int b) { return a / b; }

        /// <summary>
        /// Divides one float by another.
        /// </summary>
        /// <returns>Quotient of a divided by b</returns>
        static float Divide(float a, float b) { return a / b; }

        /// <summary>
        /// Divides one double by another.
        /// </summary>
        /// <returns>Quotient of a divided by b</returns>
        static double Divide(double a, double b) { return a / b; }
        static int CalculateExpression(int X, int B, int Y)
        {
            return (X + B * 10) / Y;
        }

       
    }
}

