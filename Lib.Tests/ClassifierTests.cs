namespace Lib.Tests;

public class ClassifierTests
{
    [Fact]
    public void Null_items_are_empty() => Assert.Equal("empty", Classifier.Describe(new Message(new Payload(null))));

    [Fact]
    public void No_items_are_empty() => Assert.Equal("empty", Classifier.Describe(new Message(new Payload([]))));

    [Fact]
    public void Some_items_are_items() => Assert.Equal("items", Classifier.Describe(new Message(new Payload([1]))));

    [Fact]
    public async Task Done_status() => Assert.Equal("done", await Classifier.DescribeStatus(0));

    [Fact]
    public async Task Pending_status() => Assert.Equal("pending", await Classifier.DescribeStatus(1));
}
