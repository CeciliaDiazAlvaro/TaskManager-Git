class TaskManager
{
    private static List<string> tasks = new List<string>();
    static void AddTask(string task)
    {
        tasks.Add(task);
    }

    static void Mais()
    {
        AddTask("Study Git");
        AddTask("Practice C#");

        foreach (string task in tasks)
        {
            Console.WriteLine(task);
        }
    }
}