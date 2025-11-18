namespace MainProgram
{
    // === 1. Делегат для пошуку символів ===
    public delegate int CharCounter(string str, char symbol);

    // === 2. Аргумент події ===
    public class MathEventArgs : EventArgs
    {
        public string Operation { get; }
        public int A { get; }
        public int B { get; }
        public int Result { get; }

        public MathEventArgs(string operation, int a, int b, int result)
        {
            Operation = operation;
            A = a;
            B = b;
            Result = result;
        }
    }
}