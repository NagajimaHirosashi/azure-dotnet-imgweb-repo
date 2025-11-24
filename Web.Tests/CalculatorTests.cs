using System;
using Web;
using Xunit;

namespace Web.Tests
{
    public class CalculatorTests
    {
        private readonly Calculator _calculator;

        public CalculatorTests()
        {
            _calculator = new Calculator();
        }

        [Fact]
        public void Add_ReturnsSum()
        {
            Assert.Equal(5, _calculator.Add(2, 3));
            Assert.Equal(0, _calculator.Add(-2, 2));
        }

        [Fact]
        public void Subtract_ReturnsDifference()
        {
            Assert.Equal(-1, _calculator.Subtract(2, 3));
            Assert.Equal(4, _calculator.Subtract(2, -2));
        }

        [Fact]
        public void Multiply_ReturnsProduct()
        {
            Assert.Equal(6, _calculator.Multiply(2, 3));
            Assert.Equal(-4, _calculator.Multiply(2, -2));
        }

        [Fact]
        public void Divide_ReturnsQuotient()
        {
            Assert.Equal(2, _calculator.Divide(6, 3));
            Assert.Equal(-2, _calculator.Divide(4, -2));
        }

        [Fact]
        public void Divide_ByZero_ThrowsException()
        {
            Assert.Throws<DivideByZeroException>(() => _calculator.Divide(1, 0));
        }
    }
}
