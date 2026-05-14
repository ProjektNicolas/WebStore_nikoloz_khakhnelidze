using WebStore.Domain.Resources;
using WebStore.Domain.ValueObjects;

namespace WebStore.Domain.Entities;

public sealed class Customer
{
    public int Id { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public Email Email { get; private set; }
    public string FullName => $"{FirstName} {LastName}";

    private Customer()
    {
    }

    public static Customer Create(string firstName, string lastName, Email email)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentNullException(CustomerDomainMessages.EmptyFirstName);

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentNullException(CustomerDomainMessages.EmptyLastName);

        return new Customer
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email
        };
    }

    public static void SetId(Customer customer, int id)
    {
        if (customer == null)
            throw new ArgumentNullException(CustomerDomainMessages.EmptyCustomer);

        if (id < 0)
            throw new InvalidOperationException(CustomerDomainMessages.NegativeId);

        customer.Id = id;
    }

    public static void UpdateEmail(Customer customer, Email newEmail)
    {
        customer.Email = newEmail;
    }
}