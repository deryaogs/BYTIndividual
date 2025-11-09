using NUnit.Framework;

[TestFixture]
public class CalculatorTests
{
    [TestFixture]
    public class ConstructorTests
    {
        [Test]
        [TestCase(5.0, 3.0, '+')]
        [TestCase(-2.5, 10.0, '-')]
        [TestCase(0.0, 0.0, '*')]
        public void CorrectProperties(double a, double b, char operation)
        {
            var calculator = new Calculator(a, b, operation);
            Assert.That(calculator.A, Is.EqualTo(a));
            Assert.That(calculator.B, Is.EqualTo(b));
            Assert.That(calculator.Operation, Is.EqualTo(operation));
        }
    }

    [TestFixture]
    public class AdditionTests
    {
        [Test]
        [TestCase(5, 3, 8)]
        [TestCase(-5, 3, -2)]
        [TestCase(-5, -3, -8)]
        [TestCase(0, 0, 0)]
        public void CalculateAddition(double a, double b, double expected)
        {
            var calculator = new Calculator(a, b, '+');
            var result = calculator.Calculate();
            Assert.That(result, Is.EqualTo(expected));
        }
    }

    [TestFixture]
    public class SubtractionTests
    {
        [Test]
        [TestCase(5, 3, 2)]
        [TestCase(3, 5, -2)]
        [TestCase(-5, 3, -8)]
        [TestCase(3, -5, 8)]
        [TestCase(0, 0, 0)]
        [TestCase(7.5, 2.5, 5.0)]
        public void CalculateSubtraction(double a, double b, double expected)
        {
            var calculator = new Calculator(a, b, '-');
            var result = calculator.Calculate();
            Assert.That(result, Is.EqualTo(expected));
        }
    }

    [TestFixture]
    public class MultiplicationTests
    {
        [Test]
        [TestCase(5, 3, 15)]
        [TestCase(-5, 3, -15)]
        [TestCase(-5, -3, 15)]
        [TestCase(0, 5, 0)]
        [TestCase(2.5, 4.0, 10.0)]
        public void CalculateMultiplication(double a, double b, double expected)
        {
            var calculator = new Calculator(a, b, '*');
            var result = calculator.Calculate();
            Assert.That(result, Is.EqualTo(expected));
        }
    }

    [TestFixture]
    public class DivisionTests
    {
        [Test]
        [TestCase(6, 3, 2)]
        [TestCase(-6, 3, -2)]
        [TestCase(6, -3, -2)]
        [TestCase(-6, -3, 2)]
        [TestCase(10, 4, 2.5)]
        [TestCase(0, 5, 0)]
        public void CalculateDivision(double a, double b, double expected)
        {
            var calculator = new Calculator(a, b, '/');
            var result = calculator.Calculate();
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void Calculate_DivideByZero()
        {
            var calculator = new Calculator(5, 0, '/');
            Assert.That(() => calculator.Calculate(), 
                Throws.TypeOf<DivideByZeroException>().With.Message.Contains("Cannot divide by zero."));
        }
        
    }

    [TestFixture]
    public class InvalidOperationTests
    {
        [Test]
        [TestCase('^')]
        [TestCase('%')]
        [TestCase(' ')]
        [TestCase('a')]
        public void Calculate_InvalidOperation(char invalidOperation)
        {
            var calculator = new Calculator(5, 3, invalidOperation);
            Assert.That(() => calculator.Calculate(), 
                Throws.TypeOf<InvalidOperationException>().With.Message.EqualTo("Invalid operation."));
        }
    }

    [TestFixture]
    public class SpecialValuesTests
    {

        [Test]
        public void Calculate_Infinity()
        {
            var calculator = new Calculator(double.PositiveInfinity, 5, '+');
            var result = calculator.Calculate();
            Assert.That(result, Is.EqualTo(double.PositiveInfinity));
        }

        [Test]
        public void Calculate_NaN()
        {
            var calculator = new Calculator(double.NaN, 5, '+');
            var result = calculator.Calculate();
            Assert.That(result, Is.NaN);
        }
        
    }
}