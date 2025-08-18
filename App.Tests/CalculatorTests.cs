using AutoFixture;
using FluentAssertions;
using System.Collections;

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

        //*******************************************************************************************************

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

        //*******************************************************************************************************

        public static IEnumerable<object[]> MultiplyTestData => new List<object[]> {
            new object[] { 2, 3, 6 },
            new object[] { 0, 5, 0 },
            new object[] { -2, 4, -8 }
        };

        [Theory]
        [MemberData(nameof(MultiplyTestData))]
        public void Multiply_ShouldReturnCorrectResult(int a, int b, int expected)
        {
            var calculator = new Calculator();
            var result = calculator.Multiply(a, b);
            result.Should().Be(expected);
        }

        //*******************************************************************************************************

        public class MultiplyTestDataClass : IEnumerable<object[]>
        {
            public IEnumerator<object[]> GetEnumerator()
            {
                yield return new object[] { 2, 3, 6 };
                yield return new object[] { 0, 5, 0 };
                yield return new object[] { -2, 4, -8 };
            }

            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }

        [Theory]
        [ClassData(typeof(MultiplyTestDataClass))]
        public void Multiply_ShouldReturnCorrectResult2(int a, int b, int expected)
        {
            var calculator = new Calculator();
            var result = calculator.Multiply(a, b);
            result.Should().Be(expected);
        }

        //*******************************************************************************************************

        [Fact]
        public void Add_ShouldReturnCorrectResult_WithRandomNumbers()
        {
            var fixture = new Fixture();
            var a = fixture.Create<int>();
            var b = fixture.Create<int>();

            var calculator = new Calculator();
            var result = calculator.Add(a, b);

            result.Should().Be(a + b);
        }

        //*******************************************************************************************************

        [Theory]
        [InlineData(new int[] { 1, 2, 3 }, 6)] // 1+2+3 = 6
        [InlineData(new int[] { 5, 5, 5, 5 }, 20)]
        public void Sum_ShouldReturnCorrectTotal(int[] numbers, int expectedSum)
        {
            var list = numbers.ToList();
            var sum = list.Sum();
            sum.Should().Be(expectedSum);
        }

        //*******************************************************************************************************

        //Naming examples;

        // Sum
        //[Fact]
        //public void GivenTwoIntegers_WhenAddIsCalled_ThenReturnsTheirSum() { /* ... */ }

        // Wrong statement
        //[Fact]
        //public void GivenZeroDenominator_WhenDivideIsCalled_ThenThrowsDivideByZeroException() { /* ... */ }

        // Collection
        //[Fact]
        //public void GivenNonEmptyList_WhenSumIsCalculated_ThenResultIsPositive() { /* ... */ }

        //*******************************************************************************************************

        //Assert types
        [Fact]
        public void AssertTypeExamples()
        {
            var result1 = 3 + 5;
            result1.Should().Be(8);
            Assert.Equal(8, result1);

            (result1 > 0).Should().BeTrue();
            Assert.True(result1 > 0);


            (result1 < 0).Should().BeFalse();
            Assert.False(result1 < 0);

            result1.Should().NotBe(8);
            Assert.NotEqual(3, result1);
        }

        [Fact]
        public void AssertTypeExamples2()
        {
            object obj = new();
            obj.Should().NotBeNull();
            obj.Should().BeNull();
            Assert.Null(obj);
            Assert.NotNull(obj);
        }


        [Fact]
        public void AssertTypeExamples3()
        {
            Calculator calculator = new();
            Action act = () => calculator.Divide(10, 0);
            Assert.Throws<DivideByZeroException>(act);
            act.Should().Throw<DivideByZeroException>();
        }

        //*******************************************************************************************************

        public static IEnumerable<object[]> MultiplyTestData2
        {
            get
            {
                var fixture = new Fixture();
                for (int i = 0; i < 5; i++) // 5 farklı senaryo
                {
                    var a = fixture.Create<int>();
                    var b = fixture.Create<int>();
                    yield return new object[] { a, b, a * b };
                }
            }
        }

        [Theory]
        [MemberData(nameof(MultiplyTestData))]
        public void Multiply_ShouldReturnCorrectResult3(int a, int b, int expected)
        {
            var sut = new Calculator();
            var result = sut.Multiply(a, b);
            result.Should().Be(expected);
        }

        //*******************************************************************************************************

        public record UserDto(string FirstName, string LastName, string Email, int Age);

        public class UserService
        {
            public bool IsAdult(UserDto user) => user.Age >= 18;
        }

        public class UserServiceTests
        {
            public static IEnumerable<object[]> UserTestData
            {
                get
                {
                    var fixture = new Fixture();

                    // 1. Senaryo: 20 yaşında yetişkin
                    var adult = fixture.Build<UserDto>()
                                       .With(u => u.Age, 20)
                                       .Create();

                    // 2. Senaryo: 16 yaşında çocuk
                    var child = fixture.Build<UserDto>()
                                       .With(u => u.Age, 16)
                                       .Create();

                    yield return new object[] { adult, true };
                    yield return new object[] { child, false };
                }
            }

            [Theory]
            [MemberData(nameof(UserTestData))]
            public void IsAdult_ShouldReturnExpectedResult(UserDto user, bool expectedResult)
            {
                // Arrange
                var service = new UserService();

                // Act
                var result = service.IsAdult(user);

                // Assert
                result.Should().Be(expectedResult);
            }
        }
    }
}