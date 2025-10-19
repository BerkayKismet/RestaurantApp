using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestaurantApp.BusinessLayer.Abstract;
using RestaurantApp.DtoLayer.BasketDto;
using RestaurantApp.EntityLayer.Entities;

namespace RestaurantAppApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasketController : ControllerBase
    {
        readonly IBasketService _basketService;
        readonly IMapper _mapper;
        public BasketController(IBasketService basketService, IMapper mapper)
        {
            _basketService = basketService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult BasketList()
        {
            var values = _mapper.Map<List<ResultBasketDto>>(_basketService.TGetListAll());
            return Ok(values);
        }

        [HttpGet("BasketListByMenuTableID/{id}")]
        public IActionResult BasketListByMenuTableID(int id)
        {
            var values = _basketService.TGetBasketByMenuTableID(id);
            return Ok(values);
        }

        [HttpPost]
        public IActionResult CreateBasket(CreateBasketDto createBasketDto)
        {
            _basketService.TAdd(new Basket()
            {
                Price = createBasketDto.Price,
                Count = createBasketDto.Count,
                TotalPrice = createBasketDto.TotalPrice,
                ProductId = createBasketDto.ProductId,
                MenuTableId = createBasketDto.MenuTableId
            });
            return Ok("Basket created successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBasket(int id)
        {
            var value = _basketService.TGetById(id);
            if (value == null)
                return NotFound("Basket not found");
            
            _basketService.TDelete(value);
            return Ok("Basket deleted successfully");
        }

        [HttpGet("{id}")]
        public IActionResult GetBasket(int id)
        {
            var value = _basketService.TGetById(id);
            if (value == null)
                return NotFound("Basket not found");
            
            return Ok(value);
        }

        [HttpPut]
        public IActionResult UpdateBasket(UpdateBasketDto updateBasketDto)
        {
            _basketService.TUpdate(new Basket()
            {
                BasketId = updateBasketDto.BasketId,
                Price = updateBasketDto.Price,
                Count = updateBasketDto.Count,
                TotalPrice = updateBasketDto.TotalPrice,
                ProductId = updateBasketDto.ProductId,
                MenuTableId = updateBasketDto.MenuTableId
            });

            return Ok("Basket updated successfully");
        }
    }
}

