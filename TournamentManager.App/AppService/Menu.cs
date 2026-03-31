namespace AppService;

public class Menu
{
    private readonly Service Service;
    public Menu(Service service)
    {
        Service = service;
    }

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("");

            string choice = Console.ReadLine();

            string[]? parts = choice?.ToLower().Split(' ');

            switch (parts?[0])
            {
                case "exit":
                    Console.WriteLine("Bye...");
                    return;

                case "add":

                    break;
            }
        }
    }
}


