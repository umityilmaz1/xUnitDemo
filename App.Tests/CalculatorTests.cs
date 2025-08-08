using FluentAssertions;

namespace App.Tests
{
    public class CalculatorTests
    {
        [Fact]
        public void Add_ShouldReturnSum_WhenGivenTwoNumbers()
        {
            var calculator = new Calculator();
            var result = calculator.Add(2, 3);
            result.Should().Be(5); //FluentAssertions Check
            //Assert.Equal(5, result); //xUnit Check
        }

        [Theory]
        [InlineData(2, 3, 6)]
        [InlineData(0, 5, 0)]
        [InlineData(-2, 4, -8)]
        [InlineData(-3, -3, 9)]
        public void Multiply_ShouldReturnCollectResult(int a, int b, int expected)
        {
            var calculator = new Calculator();
            var result = calculator.Multiply(a, b);
            result.Should().Be(expected);
            //Assert.Equal(expected, result);
        }
    }
}
