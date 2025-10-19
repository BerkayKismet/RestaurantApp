using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.DtoLayer.MoneyCaseDto
{
    public class UpdateMoneyCaseDto
    {
        public int MoneyCaseId { get; set; }
        public decimal TotalAmount { get; set; }
    }
}

