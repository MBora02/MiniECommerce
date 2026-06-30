using MiniECommerce.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniECommerce.Data.Interfaces
{
    public interface IUnitOfWork:IDisposable
    {
        IRepository<Category> Categories { get; }

        IRepository<Product> Products { get; }

        IRepository<Announcement> Announcements { get; }

        IRepository<Order> Orders { get; }

        IRepository<Favorite> Favorites { get; }

        IRepository<Contact> Contacts { get; }

        IRepository<Profile> Profiles { get; }

        Task SaveAsync();
    }
}
