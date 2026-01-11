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
    internal class UserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }
        public User Create(string username,string password)
        {
            User user = new User
            {
                UserName = username,
                Password = password,
                Balance = 1000m
            };
            _context.Users.Add(user);  
            _context.SaveChanges();
            return user;
        }
        public List<User> GetAll()
        {
            return _context.Users.Include(u=>u.Orders).ToList();
        }
        public User? GetById(int id)
        {
            return _context.Users.Include(u=>u.Orders).FirstOrDefault(u => u.Id == id);
        } 
        public void Update(User user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();
        }
        public void Delete(int id)
        {
         User? user= GetById(id);   
            if (user != null)
            {
                _context.Remove(user);
                _context.SaveChanges();
            }
        }
        public User? Login(string username, string password)
        {
            return  _context.Users.FirstOrDefault(u=> u.UserName== username && u.Password == password);
        }

    }
}
