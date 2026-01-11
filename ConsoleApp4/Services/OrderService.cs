using ConsoleApp4.DAL;
using ConsoleApp4.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4.Services
{
    internal class OrderService
    {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }
        public Order Create(Order order)
        {
            User? user = _context.Users.FirstOrDefault(u => u.Id == order.UserId);
            AppProduct? product = _context.AppProducts.FirstOrDefault(a => a.Id == order.AppProductId);
            if (product == null)
            {
                Console.WriteLine("Product not found");
            }
            if (user == null)
            {
                Console.WriteLine("User not found");
            }
            order.OrderDate = DateTime.Now;
            if (user.Balance >= product.Price)
            {
                user.Balance -= product.Price;
                order.IsSuccesful = true;
            }
            else
            {
                order.IsSuccesful = false;
            }
            _context.Orders.Add(order);
            _context.SaveChanges();
            return order;
        }
        public List<Order> GetAll()
        {
            return _context.Orders.Include(o => o.User).Include(o => o.AppProduct).ToList();
        }
        public Order? GetById(int id)
        {
            return _context.Orders.Include(o => o.User).Include(o => o.AppProduct).FirstOrDefault(o => o.Id == id);
        }
        public void Delete(int id)
        {
            Order? order = GetById(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                _context.SaveChanges();
            }
        }
    }
}

