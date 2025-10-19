using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using RestaurantApp.BusinessLayer.Abstract;
using RestaurantApp.DtoLayer.MoneyCaseDto;
using RestaurantApp.EntityLayer.Entities;

namespace RestaurantAppApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoneyCasesController : ControllerBase
    {
        readonly IMoneyCaseService _moneyCaseService;
        readonly IMapper _mapper;

        public MoneyCasesController(IMoneyCaseService moneyCaseService, IMapper mapper)
        {
            _moneyCaseService = moneyCaseService;
            _mapper = mapper;
        }

        [HttpGet("TotalMoneyCaseAmount")]
        public IActionResult TotalMoneyCaseAmount()
        {
            return Ok(_moneyCaseService.TTotalMoneyCaseAmount());
        }

        [HttpGet]
        public IActionResult MoneyCaseList()
        {
            var values = _mapper.Map<List<ResultMoneyCaseDto>>(_moneyCaseService.TGetListAll());
            return Ok(values);
        }

        [HttpPost]
        public IActionResult CreateMoneyCase(CreateMoneyCaseDto createMoneyCaseDto)
        {
            _moneyCaseService.TAdd(new MoneyCase()
            {
                TotalAmount = createMoneyCaseDto.TotalAmount
            });
            return Ok("MoneyCase created successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteMoneyCase(int id)
        {
            var value = _moneyCaseService.TGetById(id);
            if (value == null)
                return NotFound("MoneyCase not found");
            
            _moneyCaseService.TDelete(value);
            return Ok("MoneyCase deleted successfully");
        }

        [HttpGet("{id}")]
        public IActionResult GetMoneyCase(int id)
        {
            var value = _moneyCaseService.TGetById(id);
            if (value == null)
                return NotFound("MoneyCase not found");
            
            var result = _mapper.Map<GetMoneyCaseDto>(value);
            return Ok(result);
        }

        [HttpPut]
        public IActionResult UpdateMoneyCase(UpdateMoneyCaseDto updateMoneyCaseDto)
        {
            _moneyCaseService.TUpdate(new MoneyCase()
            {
                MoneyCaseId = updateMoneyCaseDto.MoneyCaseId,
                TotalAmount = updateMoneyCaseDto.TotalAmount
            });
            return Ok("MoneyCase updated successfully");
        }
    }
}
