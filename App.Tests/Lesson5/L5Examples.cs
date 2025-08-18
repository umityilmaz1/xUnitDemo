using App.Tests.Mock;
using AutoFixture;
using FluentAssertions;
using Moq;
using System.Collections;
using System.Text.Json;
using static App.Tests.Lesson5.L5Examples;

namespace App.Tests.Lesson5
{
    public class L5Examples
    {
        //public record Address(string City, string Street);
        //public record UserDto(Guid Id, string Name, int Age, Address? Address);

        public class Address
        {
            public string City { get; set; } = default!;
            public string Street { get; set; } = default!;
        }

        public class UserDto
        {
            public Guid Id { get; set; }
            public string Name { get; set; } = default!;
            public int Age { get; set; }
            public Address? Address { get; set; }   // nullable!
        }

        [Fact]
        public void AutoFixture_ShouldFillNestedObjects()
        {
            var fixture = new Fixture();
            var user = fixture.Create<UserDto>();

            user.Name.Should().NotBeNullOrEmpty();
            user.Address.City.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public void AutoFixture_WithOverrides()
        {
            var fixture = new Fixture();
            var user = fixture.Build<UserDto>()
                              .With(u => u.Age, 25) // yaşı sabit
                              .Without(u => u.Address) // adresi boş bırak, nesne record tipinde olduğunda null değeri set edilemiyor bu yüzden record tipleri class'a çevrildi yukarıda
                              .Create();

            user.Age.Should().Be(25);
            user.Address.Should().BeNull();
        }

        //*********************************************************************************************************

        public static IEnumerable<object[]> UserData
        {
            get
            {
                var fixture = new Fixture();
                yield return new object[] { fixture.Build<UserDto>().With(u => u.Age, 17).Create(), false };
                yield return new object[] { fixture.Build<UserDto>().With(u => u.Age, 21).Create(), true };
            }
        }

        [Theory]
        [MemberData(nameof(UserData))]
        public void IsAdult_Test(UserDto user, bool expected)
        {
            var service = new UserService();
            service.IsAdult(user).Should().Be(expected);
        }

        //*********************************************************************************************************

        [Theory]
        [ClassData(typeof(UserDataClass))]
        public void IsAdult_Test2(UserDto user, bool expected)
        {
            var service = new UserService();
            service.IsAdult(user).Should().Be(expected);
        }

        //*********************************************************************************************************

        public static IEnumerable<object[]> UserDataFromJson
        {
            get
            {
                var json = "[\r\n  { \"Name\": \"Ali\", \"Age\": 17 },\r\n  { \"Name\": \"Ayşe\", \"Age\": 22 }\r\n]\r\n";
                //var json = File.ReadAllText("users.json");
                var users = JsonSerializer.Deserialize<List<UserDto>>(json);
                foreach (var user in users)
                {
                    yield return new object[] { user, user.Age >= 18 };
                }
            }
        }

        [Theory]
        [MemberData(nameof(UserDataFromJson))]
        public void IsAdult_Test3(UserDto user, bool expected)
        {
            var service = new UserService();
            service.IsAdult(user).Should().Be(expected);
        }
    }

    public class UserService
    {
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo) => _repo = repo;
        public UserService() { }
        public bool IsAdult(UserDto user) => user.Age >= 18;
    }

    public class UserDataClass : IEnumerable<object[]>
    {
        public IEnumerator<object[]> GetEnumerator()
        {
            var fixture = new Fixture();
            yield return new object[] { fixture.Build<UserDto>().With(u => u.Age, 10).Create(), false };
            yield return new object[] { fixture.Build<UserDto>().With(u => u.Age, 25).Create(), true };
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}