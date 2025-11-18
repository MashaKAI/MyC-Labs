namespace MainProgram
{
    // === 3. Компонент із подіями ===
    public class MathComponent
    {
        // Подія (стандартний делегат)
        public event EventHandler<MathEventArgs>? OperationPerformed;

        protected void OnOperationPerformed(string op, int a, int b, int res)
        {
            OperationPerformed?.Invoke(this, new MathEventArgs(op, a, b, res));
        }

        public int Add(int a, int b)
        {
            int r = a + b;
            OnOperationPerformed("Додавання", a, b, r);
            return r;
        }

        public int Sub(int a, int b)
        {
            int r = a - b;
            OnOperationPerformed("Віднімання", a, b, r);
            return r;
        }

        public int Mul(int a, int b)
        {
            int r = a * b;
            OnOperationPerformed("Множення", a, b, r);
            return r;
        }

        public int Div(int a, int b)
        {
            int r = a / b;
            OnOperationPerformed("Цілочисельне ділення", a, b, r);
            return r;
        }
    }
}
