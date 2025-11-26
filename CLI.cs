public class CLI {
    public static void run() {
        TaskManager taskManager = new TaskManager();
        while (true) {
            string line = Console.ReadLine();
            string[] splits = line.Split(" ");
            switch (splits[0]) {
                case "RT":
                    string description = splits[1];
                    int taskId = taskManager.RegisterTask(description);
                    Console.WriteLine($"Tarefa registada com identificador {taskId}.");
                    break;
                case "LT":
                    Task[] tasks = taskManager.GetTasks();
                    foreach(Task task in tasks) {
                        Console.WriteLine(task.Description);
                    }
                    break;
                case "MT":
                    string id = splits[1];
                    int intId = Convert.ToInt16(id);
                    taskManager.CompleteTask(intId);
                    Console.WriteLine("Tarefa concluída.");
                    break;
                case "Q":
                    return;
                default:
                    Console.WriteLine("Escreveu comando diferente de RT.");
                    break;
            }

        }
    }
}