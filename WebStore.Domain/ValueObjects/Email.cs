using System.Text.RegularExpressions;
using WebStore.Domain.Resources;


namespace WebStore.Domain.ValueObjects
{
    public sealed class Email
    {
        public string Value { get; private set; }

        private Email() 
        { 
        }

        public static Email Create(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentNullException(EmailMessages.EmptyEmail);

            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(email, pattern))
                throw new InvalidOperationException(EmailMessages.InvalidEmail);

            return new Email { Value = email };
        }

        public override string ToString() => Value;
    }
}
