using TaskApi.Data;

namespace TaskApi.Tests;

public class TaskItemTests
{
    [Fact]
    public void NewTaskItem_ShouldHaveSensibleDefaults()
    {
        var item = new TaskItem { Title = "Learn GitHub Actions" };

        Assert.Equal("Learn GitHub Actions", item.Title);
        Assert.False(item.IsDone);
        Assert.Equal(DateTimeKind.Utc, item.CreatedAtUtc.Kind);
    }

    [Fact]
    public void TaskItem_CanBeMarkedAsDone()
    {
        var item = new TaskItem { Title = "Write xUnit Tests", IsDone = true };

        Assert.True(item.IsDone);
    }
}
