using BCrypt.Net;
using WebStore.Domain.Resources;

namespace WebStore.Domain.ValueObjects
{
    public sealed class Password
    {
        public string Value { get; private set; }

        private Password() { }

        private Password(string hashedPassword)
        {
            Value = hashedPassword;
        }

        public static Password Create(string password)
        {
            if (password == null || string.IsNullOrWhiteSpace(password))
                throw new ArgumentNullException(PasswordMessages.EmptyPassword);

            if (password.Length < 6)
                throw new InvalidOperationException(PasswordMessages.PasswordMinLength);

            if (!password.Any(char.IsUpper))
                throw new InvalidOperationException(PasswordMessages.CheckUpper);

            if (!password.Any(char.IsDigit))
                throw new InvalidOperationException(PasswordMessages.CheckDigit);

            if (password.All(char.IsLetterOrDigit))
                throw new InvalidOperationException(PasswordMessages.CheckSpecialCharacter);

            return new Password { Value = BCrypt.Net.BCrypt.HashPassword(password) };
        }

        public bool Verify(string inputPassword)
        {
            return BCrypt.Net.BCrypt.Verify(inputPassword, Value);
        }

        public override bool Equals(object? obj)
            => obj is Password other && Value == other.Value;

        public override int GetHashCode()
            => Value.GetHashCode();

        public override string ToString() => Value;
    }
}
