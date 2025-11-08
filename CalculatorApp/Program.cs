namespace CalculatorApp
{
    public class Program
    {
        public static void Main(string[] args)
        { 
            var add = new Calculator(10, 5, '+');
            Console.WriteLine("10 + 5 = " + add.Calculate());
            
            var sub = new Calculator(20, 7, '-');
            Console.WriteLine("20 - 7 = " + sub.Calculate());
            
            var mul = new Calculator(6, 6, '*');
            Console.WriteLine("6 * 6 = " + mul.Calculate());
            
            var div = new Calculator(100, 10, '/');
            Console.WriteLine("100 / 10 = " + div.Calculate());
            
            try
            {
                var divByZero = new Calculator(10, 0, '/');
                Console.WriteLine("10 / 0 = " + divByZero.Calculate());
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("10 / 0 = Error: " + ex.Message);
            }
            
            try
            {
                var invalidOp = new Calculator(10, 5, '%');
                Console.WriteLine("10 % 5 = " + invalidOp.Calculate());
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("10 % 5 = " + ex.Message);
            }
        }
    }
}