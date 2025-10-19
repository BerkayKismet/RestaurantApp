using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestaurantApp.BusinessLayer.Abstract;
using RestaurantApp.DtoLayer.OrderDetailDto;
using RestaurantApp.EntityLayer.Entities;

namespace RestaurantAppApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderDetailController : ControllerBase
    {
        readonly IOrderDetailService _orderDetailService;
        readonly IMapper _mapper;
        public OrderDetailController(IOrderDetailService orderDetailService, IMapper mapper)
        {
            _orderDetailService = orderDetailService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult OrderDetailList()
        {
            var values = _mapper.Map<List<ResultOrderDetailDto>>(_orderDetailService.TGetListAll());
            return Ok(values);
        }

        [HttpPost]
        public IActionResult CreateOrderDetail(CreateOrderDetailDto createOrderDetailDto)
        {
            _orderDetailService.TAdd(new OrderDetail()
            {
                ProductID = createOrderDetailDto.ProductID,
                Count = createOrderDetailDto.Count,
                UnitPrice = createOrderDetailDto.UnitPrice,
                TotalPrice = createOrderDetailDto.TotalPrice,
                OrderID = createOrderDetailDto.OrderID
            });
            return Ok("OrderDetail created successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteOrderDetail(int id)
        {
            var value = _orderDetailService.TGetById(id);
            if (value == null)
                return NotFound("OrderDetail not found");
            
            _orderDetailService.TDelete(value);
            return Ok("OrderDetail deleted successfully");
        }

        [HttpGet("{id}")]
        public IActionResult GetOrderDetail(int id)
        {
            var value = _orderDetailService.TGetById(id);
            if (value == null)
                return NotFound("OrderDetail not found");
            
            return Ok(value);
        }

        [HttpPut]
        public IActionResult UpdateOrderDetail(UpdateOrderDetailDto updateOrderDetailDto)
        {
            _orderDetailService.TUpdate(new OrderDetail()
            {
                OrderDetailID = updateOrderDetailDto.OrderDetailID,
                ProductID = updateOrderDetailDto.ProductID,
                Count = updateOrderDetailDto.Count,
                UnitPrice = updateOrderDetailDto.UnitPrice,
                TotalPrice = updateOrderDetailDto.TotalPrice,
                OrderID = updateOrderDetailDto.OrderID
            });

            return Ok("OrderDetail updated successfully");
        }
    }
}

