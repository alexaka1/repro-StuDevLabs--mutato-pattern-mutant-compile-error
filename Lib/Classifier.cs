namespace Lib;

public enum Status { Pending, Done }

// Message, Payload and Store come from the Generator project.
public static class Classifier
{
    public static string Describe(Message message)
    {
        switch (message)
        {
            case { Data.Items: null or [] }:
                return "empty";
            default:
                return "items";
        }
    }

    public static async Task<string> DescribeStatus(int id) => Label(await Store.GetStatusAsync(id) is Status.Done);

    private static string Label(bool done) => done ? "done" : "pending";
}
