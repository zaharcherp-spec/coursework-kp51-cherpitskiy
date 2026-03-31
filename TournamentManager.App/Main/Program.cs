using AppService;
namespace Main;

class Program
{
    static void Main()
    {
        Service service = new Service();

        Menu menu = new Menu(service);
        menu.Run();
    }
}









