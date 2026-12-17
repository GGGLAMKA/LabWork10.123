using Xunit;
using LabWork10;

namespace Test
{
    public class UnitTest1
    {
        [Theory]
        [InlineData("Password1")]
        [InlineData("1234567a")]
        [InlineData("StrongPass99!")]
        public void ValidatePassword_ValidPasswords_ReturnsTrue(string password)
        {
            bool result = PasswordValidator.ValidatePassword(password);
            Assert.True(result);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("Pass1")]
        [InlineData("Password")]
        [InlineData("12345678")]
        [InlineData("Пароль123")]
        public void ValidatePassword_InvalidPasswords_ReturnsFalse(string? password)
        {
            bool result = PasswordValidator.ValidatePassword(password);
            Assert.False(result);
        }
    }
}
