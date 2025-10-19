using RestaurantApp.DataAccessLayer.Abstract;
using RestaurantApp.DataAccessLayer.Concrete;
using RestaurantApp.DataAccessLayer.Repositories;
using RestaurantApp.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.DataAccessLayer.EntityFramework
{
	public class EfMenuTableDal : GenericRepository<MenuTable>, IMenuTableDal
	{
		private readonly SignalRContext _context;

		public EfMenuTableDal(SignalRContext context) : base(context)
		{
			_context = context;
		}

		public int MenuTableCount()
		{
			return _context.MenuTables.Count();
		}
	}
}