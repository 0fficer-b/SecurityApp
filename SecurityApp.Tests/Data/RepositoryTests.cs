using SecurityApp.Data;
using SecurityApp.Models;

namespace SecurityApp.Tests.Data;

public sealed class RepositoryTests
{
    private readonly CrewRepository _crews;


    public RepositoryTests()
    {
        _crews = new CrewRepository();
        _crews.Add(new Crew(1, "Сидоров"));
        _crews.Add(new Crew(2, "Кузнецов"));
    }

    [Fact]
    public void Add_NewItem_AppearsInGetAll()
    {
        _crews.Add(new Crew(3, "Попов"));

        Assert.Equal(3, _crews.GetAll().Count);
    }

    [Fact]
    public void Add_DuplicateId_Throws()
    {
        Assert.Throws<ArgumentException>(() => _crews.Add(new Crew(1, "Другой")));
        Assert.Equal(2, _crews.GetAll().Count);   // Дубликат не должен попасть в хранилище
    }

    [Fact]
    public void Add_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => _crews.Add(null!));
    }

    [Fact]
    public void GetById_Existing_ReturnsItem()
    {
        Assert.Equal("Кузнецов", _crews.GetById(2)?.CommanderName);
    }

    [Fact]
    public void GetById_Missing_ReturnsNull()
    {
        Assert.Null(_crews.GetById(99));
    }

    [Fact]
    public void Remove_Existing_ReturnsTrueAndRemoves()
    {
        Assert.True(_crews.Remove(1));
        Assert.Null(_crews.GetById(1));
        Assert.Single(_crews.GetAll());
    }

    [Fact]
    public void Remove_Missing_ReturnsFalse()
    {
        Assert.False(_crews.Remove(99));
        Assert.Equal(2, _crews.GetAll().Count);
    }
}
