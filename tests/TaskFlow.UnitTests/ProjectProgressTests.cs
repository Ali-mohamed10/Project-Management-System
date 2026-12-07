using TaskFlow.Domain.Entities;
using Xunit;
using TaskStatus = TaskFlow.Domain.Enums.TaskStatus;

namespace TaskFlow.UnitTests;

public class ProjectProgressTests
{
    [Fact]
    public void EmptyProject_HasZeroProgress()
    {
        Assert.Equal(0, new Project().ProgressPercentage);
    }

    [Theory]
    [InlineData(0, 4, 0)]
    [InlineData(1, 4, 25)]
    [InlineData(2, 3, 67)]
    [InlineData(4, 4, 100)]
    public void Progress_ReflectsCompletedTasks(int completed, int total, int expected)
    {
        var project = new Project();
        for (var i = 0; i < total; i++)
            project.Tasks.Add(new TaskItem { Status = i < completed ? TaskStatus.Done : TaskStatus.ToDo });

        Assert.Equal(expected, project.ProgressPercentage);
    }
}
