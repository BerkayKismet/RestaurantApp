using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RestaurantApp.EntityLayer.Entities;

namespace RestaurantApp.DataAccessLayer.Concrete
{
    public class SignalRContext : DbContext
    {
        public SignalRContext()
        {
        }

        public SignalRContext(DbContextOptions<SignalRContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Connection string is configured in Program.cs
            // This method is kept for migration purposes only
        }

        public DbSet<About> Abouts { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Discount> Discounts { get; set; }
        public DbSet<Feature> Features { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<SocialMedia> SocialMedias { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<MoneyCase> MoneyCases { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<MenuTable> MenuTables { get; set; }
        public DbSet<Basket> Baskets { get; set; }

    }
}
