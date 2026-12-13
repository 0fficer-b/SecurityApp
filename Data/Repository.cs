namespace SecurityApp.Data;

public abstract class Repository<T> where T : class, IEntity
{
    protected readonly List<T> items = new List<T>();

    public virtual void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (GetById(item.Id) != null) throw new ArgumentException($"ID {item.Id} уже занят");

        items.Add(item);
    }

    public T? GetById(int id)
    {
        foreach (var item in items)
        {
            if (item.Id == id) return item;
        }
        return null;
    }

    public IReadOnlyList<T> GetAll() => items;

    public bool Remove(int id)
    {
        var item = GetById(id);
        if (item != null) return items.Remove(item);
        return false;
    }
}