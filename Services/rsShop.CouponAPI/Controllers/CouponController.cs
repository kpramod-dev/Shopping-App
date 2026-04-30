using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using rsShop.CouponAPI.Data;
using rsShop.CouponAPI.DTOs;
using rsShop.CouponAPI.Models;

namespace rsShop.CouponAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CouponController : ControllerBase
    {
        private readonly AppDbContext _db;
        private ResponseDto _response;
        private IMapper _mapper;

        public CouponController(AppDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
            _response = new ResponseDto();
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<ActionResult<ResponseDto>> GetCouponById(int id)
        {
            try
            {
                var coupon = await _db.Coupons.FindAsync(id);
                if (coupon == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Coupon not found.";
                    return NotFound(_response);
                }

                _response.Result = _mapper.Map<CouponDto>(coupon);
                _response.IsSuccess = true;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet]
        [Route("GetCouponByCode/{code}")]
        public async Task<ActionResult<ResponseDto>> GetCouponByCode(string code)
        {
            try
            {
                var coupon = await _db.Coupons.FirstOrDefaultAsync(c => c.CouponCode.ToLower() == code.ToLower());
                if (coupon == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Coupon not found.";
                    return NotFound(_response);
                }

                _response.Result = _mapper.Map<CouponDto>(coupon);
                _response.IsSuccess = true;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpGet]
        [Route("")]
        public async Task<ActionResult<ResponseDto>> GetAllCoupons()
        {
            try
            {
                var coupons = await _db.Coupons.ToListAsync();
                _response.Result = _mapper.Map<List<CouponDto>>(coupons);
                _response.IsSuccess = true;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpPost]
        [Route("")]
        [Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<ResponseDto>> CreateCoupon([FromBody] CouponDto couponDto)
        {
            try
            {
                var coupon = _mapper.Map<Coupon>(couponDto);
                _db.Coupons.Add(coupon);
                await _db.SaveChangesAsync();

                var options = new Stripe.CouponCreateOptions
                {
                    AmountOff = (long)(couponDto.DiscountAmount * 100),
                    Name = couponDto.CouponCode,
                    Currency = "usd",
                    Id = couponDto.CouponCode,
                };
                var service = new Stripe.CouponService();
                service.Create(options);

                _response.Result = _mapper.Map<CouponDto>(coupon);
                _response.IsSuccess = true;
                return CreatedAtAction(nameof(GetCouponById), new { id = coupon.CouponId }, _response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpPut]
        [Route("{id:int}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<ResponseDto>> UpdateCoupon(int id, [FromBody] CouponDto couponDto)
        {
            try
            {
                if (id != couponDto.CouponId)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Coupon ID mismatch.";
                    return BadRequest(_response);
                }

                var coupon = await _db.Coupons.FindAsync(id);
                if (coupon == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Coupon not found.";
                    return NotFound(_response);
                }

                _mapper.Map(couponDto, coupon);
                _db.Coupons.Update(coupon);
                await _db.SaveChangesAsync();

                _response.Result = _mapper.Map<CouponDto>(coupon);
                _response.IsSuccess = true;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }

        [HttpDelete]
        [Route("{id:int}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<ResponseDto>> DeleteCoupon(int id)
        {
            try
            {
                var coupon = await _db.Coupons.FindAsync(id);
                if (coupon == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Coupon not found.";
                    return NotFound(_response);
                }

                _db.Coupons.Remove(coupon);
                await _db.SaveChangesAsync();

                var service = new Stripe.CouponService();
                service.Delete(coupon.CouponCode);

                _response.IsSuccess = true;
                _response.Message = "Coupon deleted successfully.";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
                return StatusCode(StatusCodes.Status500InternalServerError, _response);
            }
        }
    }
}
