using ConsoleApp4.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4.Models
{
    internal class Order:BaseEntity
    {
        public bool IsSuccesful {  get; set; }
        public DateTime OrderDate { get; set; }= DateTime.Now;
        public int UserId { get; set; }
        public User User { get; set; }
        public int AppProductId { get; set; }
        public AppProduct AppProduct { get; set; }
    }
}
