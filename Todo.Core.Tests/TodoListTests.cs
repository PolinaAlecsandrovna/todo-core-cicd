using Todo.Core;

namespace Todo.Core.Tests;

public class TodoListTests
{
    [Fact]
    public void Add_IncreasesCount()
    {
        var list = new TodoList();

        list.Add(" task ");

        Assert.Equal(1, list.Count);
        Assert.Equal("task", list.Items.First().Title);
    }

    [Fact]
    public void Remove_ById_Works()
    {
        var list = new TodoList();
        var item = list.Add("a");

        Assert.True(list.Remove(item.Id));
        Assert.Equal(0, list.Count);
    }

    [Fact]
    public void Find_ReturnsMatches()
    {
        var list = new TodoList();
        list.Add("Buy milk");
        list.Add("Read book");

        var found = list.Find("buy").ToList();

        Assert.Single(found);
        Assert.Equal("Buy milk", found[0].Title);
    }

    [Fact]
    public void MarkDone_SetsIsDone()
    {
        var list = new TodoList();
        var item = list.Add("write report");

        Assert.True(list.MarkDone(item.Id));
        Assert.True(item.IsDone);
        Assert.False(list.MarkDone(Guid.NewGuid()));
    }

    [Fact]
    public void Add_WithNullTitle_Throws()
    {
        var list = new TodoList();

        Assert.Throws<ArgumentNullException>(() => list.Add(null!));
    }

    [Fact]
    public void Save_And_Load_RestoresItems()
    {
        var path = Path.Combine(Path.GetTempPath(), $"todo-{Guid.NewGuid():N}.json");

        try
        {
            var source = new TodoList();
            var first = source.Add("Buy milk");
            var second = source.Add("Read book");
            source.MarkDone(second.Id);

            source.Save(path);

            Assert.True(File.Exists(path));

            var restored = new TodoList();
            restored.Load(path);

            Assert.Equal(2, restored.Count);
            Assert.Equal(first.Id, restored.Items[0].Id);
            Assert.Equal("Buy milk", restored.Items[0].Title);
            Assert.False(restored.Items[0].IsDone);
            Assert.Equal(second.Id, restored.Items[1].Id);
            Assert.True(restored.Items[1].IsDone);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Load_ReplacesExistingItems()
    {
        var path = Path.Combine(Path.GetTempPath(), $"todo-{Guid.NewGuid():N}.json");

        try
        {
            var source = new TodoList();
            source.Add("only item");
            source.Save(path);

            var target = new TodoList();
            target.Add("old 1");
            target.Add("old 2");
            target.Load(path);

            Assert.Equal(1, target.Count);
            Assert.Equal("only item", target.Items[0].Title);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Load_MissingFile_Throws()
    {
        var list = new TodoList();
        var path = Path.Combine(Path.GetTempPath(), $"missing-{Guid.NewGuid():N}.json");

        Assert.Throws<FileNotFoundException>(() => list.Load(path));
    }
}
