class Task
{
    public string Name { get; set; }
    public bool IsCompleted { get; set; }

    public Task(string name)
    {
        Name = name;
        IsCompleted = false;
    }
}
class TaskManager
{
    private static List<Task> tasks = new List<Task>();
    static void AddTask(string name)
    {
        tasks.Add(new Task(name);
    }

    static void CompleteTask(string name)
    {
        Task task = tasks.Find(task => task.Name == name);
        if (task == null)
        {
            Console.WriteLine("Unable to find the Task");
            return;
        }

        task.IsCompleted = true;
    }

    static void Main()
    {
        AddTask("Study Git");
        AddTask("Practice C#");

        CompleteTask("Study Git");

        foreach (Task task in tasks)
        {
            Console.WriteLine($"{task.Name} - Completed: {task.IsCompleted}");
        }
    }
}