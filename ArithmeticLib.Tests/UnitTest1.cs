using ArithmeticLib;
using Xunit;

namespace ArithmeticLib.Tests
{
    public class ArithmeticTests
    {
        private readonly Arithmetic _arithmetic;

        public ArithmeticTests()
        {
            _arithmetic = new Arithmetic();
        }

        [Fact]
        public void SumOfTwoNumbers_ShouldReturnCorrectSum()
        {
            int result = _arithmetic.SumOfTwoNumbers(10, 5);
            Assert.Equal(15, result);
        }

        [Fact]
        public void DifferenceOfTwoNumbers_ShouldReturnCorrectDifference()
        {
            int result = _arithmetic.DifferenceOfTwoNumbers(10, 5);
            Assert.Equal(5, result);
        }

        [Fact]
        public void ProductOfTwoNumbers_ShouldReturnCorrectProduct()
        {
            int result = _arithmetic.ProductOfTwoNumbers(10, 5);
            Assert.Equal(50, result);
        }

        [Fact]
        public void DivisionOfTwoNumbers_ShouldReturnCorrectQuotient()
        {
            double result = _arithmetic.DivisionOfTwoNumbers(10, 5);
            Assert.Equal(2, result);
        }

        [Fact]
        public void DivisionOfTwoNumbers_DivideByZero_ShouldThrowException()
        {
            Assert.Throws<DivideByZeroException>(() => _arithmetic.DivisionOfTwoNumbers(10, 0));
        }
    }
}
