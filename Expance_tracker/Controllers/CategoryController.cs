using Expance_tracker.DTOs;
using Expance_tracker.Repository.IRepositories;
using Expance_tracker.Repository.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Expance_tracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _catrepo;

        public CategoryController(ICategoryRepository catrepo)
        {
            _catrepo = catrepo;
        }

        [HttpGet("getAllCategory")]
        public async Task<IActionResult> getAllcategory(int userid)
        {
            try
            {
                var data = await _catrepo.GetAllCategory(userid);
                if(data == null)
                {
                    return NotFound(new { message = "data not found" });
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error", error = ex.Message });
            }
        }

        [HttpGet("getExpenseCategory")]
        public async Task<IActionResult> GetExpenseCategory(int userid)
        {
            try
            {
                var data = await _catrepo.GetExpenseCategory(userid);
                if (data == null)
                {
                    return NotFound(new { message = "data not found" });
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error", error = ex.Message });
            }
        }

        [HttpGet("getIncomeCategory")]
        public async Task<IActionResult> GetIncomeCategory(int userid)
        {
            try
            {
                var data = await _catrepo.GetIncomeCategory(userid);
                if (data == null)
                {
                    return NotFound(new { message = "data not found" });
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error", error = ex.Message });
            }
        }

        [HttpPost("AddCategory")]
        public async Task<IActionResult> addCategory(AddCategory cat)
        {
            try
            {
                var categoryId = await _catrepo.AddCategory(cat);

                return Ok(new
                {
                    Success = true,
                    CategoryId = categoryId,
                    Message = "Category added successfully."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error", error = ex.Message });
            }
        }

        [HttpDelete("DeleteCategory")]
        public async Task<IActionResult> DeleteCategory(int categoryId, int userId)
        {
            try
            {
                var rowsAffected = await _catrepo.DeleteCategory(categoryId, userId);

                if (rowsAffected == 0)
                {
                    return NotFound(new { message = "Error" });
                }

                return Ok(new { message = "Category deleted Succesfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error", error = ex.Message });
            }
        }

        [HttpGet("getCategoryWiseData")]
        public async Task<IActionResult> GetCategoryWiseData(int UserId, string TransactionType)
        {
            try
            {
                var data = await _catrepo.GetCategoryWiseData(UserId, TransactionType);
                if (data == null)
                {
                    return NotFound(new { message = "data not found" });
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error", error = ex.Message });
            }
        }
    }
}
