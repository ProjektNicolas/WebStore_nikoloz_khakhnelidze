using WebStore.Domain.Resources;
using WebStore.Domain.ValueObjects;

namespace WebStore.Domain.Entities;

public sealed class Admin
{
    public int Id { get; private set; }
    public string Username { get; private set; }
    public Password Password { get; private set; }

    private Admin() { }

    public static Admin Create(string userName, Password password)
    {
        if (string.IsNullOrWhiteSpace(userName))
            throw new ArgumentNullException(UserDomainMessages.EmptyUserName);

        return new Admin
        {
            Username = userName,
            Password = password,
        };
    }

    public static void SetId(Admin user, int id) 
    {
        if(user == null)
            throw new ArgumentNullException(UserDomainMessages.EmpthyUser);
        
        if (id <= 0)
            throw new ArgumentNullException(UserDomainMessages.NegativeId);

        user.Id = id;
    }

    public static void UpdatePassword(Admin user, Password newPassword)
    {
        if (user == null)
            throw new ArgumentNullException(UserDomainMessages.EmpthyUser);

        user.Password = newPassword;
    }
}
