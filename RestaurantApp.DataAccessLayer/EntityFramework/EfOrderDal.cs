using RestaurantApp.DataAccessLayer.Abstract;
using RestaurantApp.DataAccessLayer.Concrete;
using RestaurantApp.DataAccessLayer.Repositories;
using RestaurantApp.EntityLayer.Constants;
using RestaurantApp.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.DataAccessLayer.EntityFramework
{
	public class EfOrderDal : GenericRepository<Order>, IOrderDal
	{
		private readonly SignalRContext _context;

		public EfOrderDal(SignalRContext context) : base(context)
		{
			_context = context;
		}

        public int ActiveOrderCount()
        {
            return _context.Orders.Where(x => x.Description == OrderStatus.ClientAtTable).Count();
        }

        public decimal TodayTotalPrice()
        {
            DateTime NowDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
            return _context.Orders.Where(x => x.Date == NowDate && x.Description == OrderStatus.AccountClosed).Sum(x => x.TotalPrice);
        }

        public int TotalOrderCount()
        {
            return _context.Orders.Count();
        }

        public decimal LastOrderPrice()
        {
            return _context.Orders.OrderByDescending(x => x.OrderID).Select(x => x.TotalPrice).FirstOrDefault();
        }
    }
}
