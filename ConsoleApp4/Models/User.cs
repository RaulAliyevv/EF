using ConsoleApp4.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4.Models
{
    internal class User:BaseEntity
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public decimal Balance { get; set; } = 1000m;

        public List<Order> Orders { get; set; } = new List<Order>();

    }
}
