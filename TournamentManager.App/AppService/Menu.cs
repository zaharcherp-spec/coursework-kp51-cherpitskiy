namespace AppService;

public class Menu
{
    public Menu()
    {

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
            Console.WriteLine();

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "0":
                    return;

                case "1":
                    break;
            }
        }
    }
}


