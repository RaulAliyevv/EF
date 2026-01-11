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
    internal class AppProductService
    {
        private readonly AppDbContext _context;
        public AppProductService(AppDbContext context)
        {
            _context = context;
        }
        public AppProduct Create(string name, string description, decimal price, int companyId)
        {
            AppProduct appProduct = new AppProduct
            {
                Name = name,
                Description = description,
                Price = price,
                CompanyId = companyId
            };
            _context.AppProducts.Add(appProduct);
            _context.SaveChanges();
            return appProduct;
        }
        public void Update(AppProduct appProduct)
        {
            _context.AppProducts.Update(appProduct);
            _context.SaveChanges();
        }
        public List<AppProduct> GetAll()
        {
            return _context.AppProducts.Include(a => a.Orders).ToList();
        }
        public AppProduct? GetByID(int id)
        {
            return _context.AppProducts.Include(a => a.Orders).FirstOrDefault(a => a.Id == id);
        }
        public void Delete(int id)
        {
            AppProduct? appProduct = GetByID(id);
            if (appProduct != null)
            {
                _context.Remove(appProduct);
                _context.SaveChanges();
            }

        }
        public List<AppProduct> GetAppProductsByUserId(int userId)
        {
            using (var context = new AppDbContext())
            {
                return context.Orders
                    .Include(o => o.AppProduct)
                    .Where(o => o.IsSuccesful && o.UserId == userId)
                    .Select(o => o.AppProduct)
                    .ToList();
            }

        }
    }
}
