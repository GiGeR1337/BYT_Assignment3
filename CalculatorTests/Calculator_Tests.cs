using CalculatorApp;

namespace CalculatorTests
{
    public class CalculatorTests
    {
        [Test]
        public void AdditionTest()
        {
            var calc = new Calculator(2, 2, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(4));
        }
        
        [Test]
        public void SubtractionTest()
        {
            var calc = new Calculator(8, 2, '-');
            Assert.That(calc.Calculate(), Is.EqualTo(6));
        }
        
        [Test]
        public void MultiplicationTest()
        {
            var calc = new Calculator(8, 2, '*');
            Assert.That(calc.Calculate(), Is.EqualTo(16));
        }
        
        [Test]
        public void DivisionTest()
        {
            var calc = new Calculator(8, 2, '/');
            Assert.That(calc.Calculate(), Is.EqualTo(4));
        }
        
        [Test]
        public void NegativeDivisionTest()
        {
            var calc = new Calculator(-8, 2, '/');
            Assert.That(calc.Calculate(), Is.EqualTo(-4));
        }
        
        [Test]
        public void FloatsAdditionTest()
        {
            var calc = new Calculator(0.1, 0.2, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(0.3).Within(0.0001));
        }
        
        [Test]
        public void DivisionByZeroThrowsExceptionTest()
        {
            var calc = new Calculator(10, 0, '/');
            Assert.Throws<DivideByZeroException>(() => calc.Calculate());
        }
        
        [Test]
        public void InvalidOperatorThrowsExceptionTest()
        {
            var calc = new Calculator(5, 2, '%');
            Assert.Throws<ArgumentException>(() => calc.Calculate());
        }
    }
}