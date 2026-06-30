using Data.Context;
using MiniECommerce.Data.Interfaces;
using MiniECommerce.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniECommerce.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IRepository<Category> Categories { get; }

        public IRepository<Product> Products { get; }

        public IRepository<Announcement> Announcements { get; }

        public IRepository<Order> Orders { get; }

        public IRepository<Favorite> Favorites { get; }

        public IRepository<Contact> Contacts { get; }

        public IRepository<Profile> Profiles { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;

            Categories = new Repository<Category>(context);
            Products = new Repository<Product>(context);
            Announcements = new Repository<Announcement>(context);
            Orders = new Repository<Order>(context);
            Favorites = new Repository<Favorite>(context);
            Contacts = new Repository<Contact>(context);
            Profiles = new Repository<Profile>(context);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}