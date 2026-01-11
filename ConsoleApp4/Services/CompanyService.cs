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
    internal class CompanyService
    {
        private readonly AppDbContext _context;

        public CompanyService(AppDbContext context)
        {
            _context = context;
        }
        public Company Create(string name, int? ownerId=null)
        {
            Company company = new Company
            {
                Name = name,
                OwnerId = ownerId,
            };
            _context.Companies.Add(company);
            _context.SaveChanges();
            return company;
        }
        public List<Company> GetAll()
        {
            return _context.Companies.Include(c => c.AppProducts).ToList();
        }
        public Company? GetById(int id)
        {
            return _context.Companies.Include(c => c.AppProducts).FirstOrDefault(c => c.Id == id);
        }
        public void Update(Company company)
        {
            _context.Companies.Update(company);
            _context.SaveChanges();
        }
        public void Delete(int id)
        {
            Company? company = GetById(id);
            if (company != null)
            {
                _context.Remove(company);
                _context.SaveChanges();
            }
        }
    }
}