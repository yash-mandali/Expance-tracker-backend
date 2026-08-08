using Expance_tracker.DTOs;
using Expance_tracker.Models;
using Expance_tracker.Repository.IRepositories;
using Expance_tracker.Repository.Repositories;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System.Text;

namespace Expance_tracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionRepository _transrepo;

        public TransactionsController(ITransactionRepository transrepo)
        {
            _transrepo = transrepo;
        }

        [HttpPost("AddTransaction")]
        public async Task<IActionResult> AddTransaction(AddTransactionRequest add)
        {
            try
            {
                var TransactionId = await _transrepo.AddTransaction(add);

                return Ok(new
                {
                    Success = true,
                    Id = TransactionId,
                    Message = "Transaction added successfully."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error", error = ex.Message });
            }
        }

        [HttpGet("getAllTransactions")]
        public async Task<IActionResult> GetAllTransactions(int userid)
        {
            try
            {
                var data = await _transrepo.GetAllTransactions(userid);
                if (data == null)
                {
                    return NotFound(new { message = "transactions not found" });
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error", error = ex.Message });
            }
        }

        [HttpPut("updateTransaction")]
        public async Task<IActionResult> updateTransaction(UpdateTransactionDTO dto)
        {
            try
            {
                var rowsAffected = await _transrepo.updateTransaction(dto);

                if (rowsAffected == 0)
                {
                    return NotFound(new {message = "Transaction not found or does not belong to the user."});
                }

                return Ok(new { message = "Transaction updated Succesfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error", error = ex.Message });
            }
        }

        [HttpDelete("DeleteTransaction")]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            try
            {
                var rowsAffected = await _transrepo.DeleteTransaction(id);

                if (rowsAffected == 0)
                {
                    return NotFound(new { message = "Transaction not found" });
                }

                return Ok(new { message = "Transaction deleted Succesfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error", error = ex.Message });
            }
        }

        [HttpGet("getTransactionByTransactionID")]
        public async Task<IActionResult> getTransactionByTID(int id)
        {
            try
            {
                var rowsAffected = await _transrepo.GetTransactionByTransactionId(id);

                if (rowsAffected == null)
                {
                    return NotFound(new { message = "Transaction not found" });
                }

                return Ok(rowsAffected);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error", error = ex.Message });
            }
        }

        [HttpGet("getTransactionSummary")]
        public async Task<IActionResult> getTransactionSummary()
        {
            try
            {
                var rowsAffected = await _transrepo.getTransactionSummary();

                if (rowsAffected == null)
                {
                    return NotFound(new { message = "summary not found" });
                }

                return Ok(rowsAffected);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error", error = ex.Message });
            }
        }

        [HttpPost("export-pdf")]
        public async Task<IActionResult> ExportPdf(ExportTransactionRequest request)
        {
            try
            {
                var data = await _transrepo.ExportTransactions(request);

                if (!data.Any())
                    return BadRequest(new { message = "No Transactions Found"});

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error", error = ex.Message });
            }
        }

  

    }
}
