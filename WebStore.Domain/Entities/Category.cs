using WebStore.Domain.Resources;

namespace WebStore.Domain.Entities;

public sealed class Category
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }

    private Category() { }

    public static Category Create(string name, string description, int? parentId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentNullException(CategoryDomainMessages.EmptyName);

        return new Category
        {
            Name = name,
            Description = description,
        };
    }

    public static void UpdateName(Category category, string newName)
    {
        if (category == null)
            throw new ArgumentNullException(CategoryDomainMessages.EmptyCategory);

        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentNullException(CategoryDomainMessages.EmptyName);

        category.Name = newName;
    }

    public static void SetId(Category category, int id)
    {
        if (category == null)
            throw new ArgumentNullException(CategoryDomainMessages.EmptyCategory);

        if (id < 0)
            throw new ArgumentNullException(CategoryDomainMessages.NegativeId);

        category.Id = id;
    }
}
