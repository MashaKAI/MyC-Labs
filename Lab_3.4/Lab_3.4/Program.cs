namespace MainProgram;

// === 4. Основна програма ===
class Program
{
    static void Main()
    {
        Console.WriteLine("=== ПУНКТ 1. Анонімний метод та лямбда ===");

        string text = "hello world";
        char symbol = 'l';

        // --- Анонімний метод ---
        CharCounter anonymousMethod = delegate (string str, char ch)
        {
            int count = 0;
            foreach (char c in str)
                if (c == ch) count++;
            return count;
        };

        // --- Лямбда-вираз ---
        CharCounter lambdaMethod = (str, ch) =>
        {
            int count = 0;
            foreach (char c in str)
                if (c == ch) count++;
            return count;
        };

        Console.WriteLine($"Анонімний метод: символ '{symbol}' зустрічається {anonymousMethod(text, symbol)} раз(и).");
        Console.WriteLine($"Лямбда-вираз:     символ '{symbol}' зустрічається {lambdaMethod(text, symbol)} раз(и).");


        Console.WriteLine("\n=== ПУНКТИ 2–3. Компонент з подіями ===");

        MathComponent math = new MathComponent();

        // Підписка на подію
        math.OperationPerformed += OnMathOperation;

        // Виклики
        math.Add(5, 3);
        math.Sub(10, 7);
        math.Mul(4, 6);
        math.Div(20, 4);

        Console.ReadLine();
    }

    // Обробник події
    static void OnMathOperation(object? sender, MathEventArgs e)
    {
        Console.WriteLine(
            $"Подія: {e.Operation}. Аргументи: {e.A} і {e.B}. Результат = {e.Result}");
    }
}
