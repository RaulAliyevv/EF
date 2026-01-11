using ConsoleApp4.Models;
using ConsoleApp4.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4.DAL
{
    internal class ManagementApplication

    {
        private readonly UserService _userService;
        private readonly AppProductService _productService;
        private readonly CompanyService _companyService;
        private readonly OrderService _orderService;

        public ManagementApplication()
        {
        }

        public ManagementApplication
        (
            UserService userService,
            AppProductService productService,
            CompanyService companyService,
            OrderService orderService
        )
        {
                _userService = userService;
                _productService = productService;
                _companyService = companyService;
                _orderService = orderService;
        }
        
        public void Run()
        {

            int num = 0;
            string str = null;
            bool result = false;


            while (!(num == 0 && result))
            {
                Console.WriteLine("1.Register\n2.Login\n0.Exit");
                str = Console.ReadLine();
                Console.Clear();
                result = int.TryParse(str, out num);
                switch (num)
                {
                    case 1:
                        Console.WriteLine("Please, input user name:");
                        string userName = Console.ReadLine();
                        Console.WriteLine("Please,input user password:");
                        string password = Console.ReadLine();
                        _userService.Create(userName,password);
                        break;
                    case 2:
                        Console.WriteLine("Please, input user name:");
                        string userName2 = Console.ReadLine();
                        Console.WriteLine("Please,input user password:");
                        string password2 = Console.ReadLine();
                        User? user = _userService.Login(userName2, password2);
                        if (user != null)
                        {

                            int num2 = 0;
                            string str2 = null;
                            bool result2 = false;


                            while (!(num2 == 0 && result2))
                            {
                                Console.WriteLine("--User Menu \n1.Show App\n2.Order\n3.My Apps");
                                str2 = Console.ReadLine();
                                Console.Clear();
                                result2 = int.TryParse(str2, out num2);
                                switch (num2)
                                {
                                    case 1:
                                        List<AppProduct> apps = _productService.GetAll();
                                        Console.WriteLine("All Apps");
                                        for (int i = 0; i < apps.Count; i++)
                                        {
                                            Console.WriteLine($"{i + 1}. {apps[i].Name} - {apps[i].Price}USD");
                                        }
                                        break;
                                    case 2:
                                        List<AppProduct> appsToOrder = _productService.GetAll();
                                        Console.WriteLine("All Apps ");
                                        for (int i = 0; i < appsToOrder.Count; i++)
                                            Console.WriteLine($"{i + 1}. {appsToOrder[i].Name} - {appsToOrder[i].Price}USD");

                                        Console.Write("Input product number: ");
                                        if (int.TryParse(Console.ReadLine(), out int index) &&
                                            index >= 1 && index <= appsToOrder.Count)
                                        {
                                            Order newOrder = new Order()
                                            {
                                                UserId = user.Id,
                                                AppProductId = appsToOrder[index-1].Id
                                            };
                                            Order order = _orderService.Create(newOrder);
                                            if (order.IsSuccesful)
                                                Console.WriteLine($"Order successfull {order.AppProduct.Name}  at {order.OrderDate}");
                                            else
                                                Console.WriteLine("You have not enough balance");
                                        }
                                        else
                                        {
                                            Console.WriteLine("Wrong Input");
                                        }
                                        break;
                                        case 3:
                                        List<AppProduct> myApps = _productService.GetAppProductsByUserId(user.Id);
                                        Console.WriteLine("All Apps");
                                        for (int i = 0; i < myApps.Count; i++)
                                        {
                                            Console.WriteLine($"{i + 1}. {myApps[i].Name} - {myApps[i].Price}USD");
                                        }
                                        break;
                                    default:
                                        Console.WriteLine("Wrong Input. Please Try Again");
                                        break;
                                }
                            }
                        }
                            break;
                       
                        case 0:
                        Console.WriteLine("Program ended");
                        break;
                    default:
                        Console.WriteLine("Wrong Input. Please Try Again");
                        break;
                }
            }
        }
    }
}
    
