namespace CalculatorApp
{
    public class Calculator
    {
        private readonly double _num1;
        private readonly double _num2;
        private readonly char _operation;

        public Calculator(double num1, double num2, char operation)
        {
            _num1 = num1;
            _num2 = num2;
            _operation = operation;
        }

        public double Calculate()
        {
            switch (_operation)
            {
                case '+':
                    return _num1 + _num2;
                case '-':
                    return _num1 - _num2;
                case '*':
                    return _num1 * _num2;
                case '/':
                    if (_num2 == 0)
                    {
                        throw new DivideByZeroException("cannot divide by 0");
                    }

                    return _num1 / _num2;
                default:
                    throw new ArgumentException("invalid operator", nameof(_operation));
            }
        }
    }
}