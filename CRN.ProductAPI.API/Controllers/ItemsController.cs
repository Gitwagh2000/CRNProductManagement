using Application.DTOs;
using Application.DTOs.Common;
using Application.Interfaces;
using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRN.ProductAPI.API.Controllers
{
    [Authorize]
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}")]
    public class ItemsController : ControllerBase
    {
        private readonly IItemService _itemService;
        private readonly IValidator<CreateItemRequest> _createValidator;
        private readonly IValidator<UpdateItemRequest> _updateValidator;

        public ItemsController(
            IItemService itemService,
            IValidator<CreateItemRequest> createValidator,
            IValidator<UpdateItemRequest> updateValidator)
        {
            _itemService = itemService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        // GET: api/v1/items/1
        [HttpGet("items/{id:int}")]
        public async Task<IActionResult> GetItem(int id)
        {
            var item = await _itemService.GetByIdAsync(id);

            if (item == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = $"Item with ID {id} was not found.",
                    Data = null,
                    TraceId = HttpContext.TraceIdentifier
                });
            }

            return Ok(new ApiResponse<ItemResponse>
            {
                StatusCode = StatusCodes.Status200OK,
                Message = "Item retrieved successfully.",
                Data = item,
                TraceId = HttpContext.TraceIdentifier
            });
        }

        // GET: api/v1/products/1/items
        [HttpGet("products/{productId:int}/items")]
        public async Task<IActionResult> GetItemsByProduct(int productId)
        {
            if (productId <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "ProductId must be greater than 0.",
                    Data = null,
                    TraceId = HttpContext.TraceIdentifier
                });
            }

            var items = await _itemService.GetByProductIdAsync(productId);

            return Ok(new ApiResponse<IEnumerable<ItemResponse>>
            {
                StatusCode = StatusCodes.Status200OK,
                Message = "Items retrieved successfully.",
                Data = items,
                TraceId = HttpContext.TraceIdentifier
            });
        }

        // POST: api/v1/products/1/items
        [HttpPost("products/{productId:int}/items")]
        public async Task<IActionResult> CreateItem(
            int productId,
            [FromBody] CreateItemRequest request)
        {
            // Route productId is the source of truth.
            request.ProductId = productId;

            var validationResult =
                await _createValidator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return BadRequest(new ApiResponse<IEnumerable<string>>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "Validation failed.",
                    Data = validationResult.Errors
                        .Select(x => x.ErrorMessage),
                    TraceId = HttpContext.TraceIdentifier
                });
            }

            var item = await _itemService.CreateAsync(request);

            if (item == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = $"Product with ID {productId} was not found.",
                    Data = null,
                    TraceId = HttpContext.TraceIdentifier
                });
            }

            return CreatedAtAction(
                nameof(GetItem),
                new { id = item.Id },
                new ApiResponse<ItemResponse>
                {
                    StatusCode = StatusCodes.Status201Created,
                    Message = "Item created successfully.",
                    Data = item,
                    TraceId = HttpContext.TraceIdentifier
                });
        }

        // PUT: api/v1/items/1
        [HttpPut("items/{id:int}")]
        public async Task<IActionResult> UpdateItem(
            int id,
            [FromBody] UpdateItemRequest request)
        {
            var validationResult =
                await _updateValidator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return BadRequest(new ApiResponse<IEnumerable<string>>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "Validation failed.",
                    Data = validationResult.Errors
                        .Select(x => x.ErrorMessage),
                    TraceId = HttpContext.TraceIdentifier
                });
            }

            var item = await _itemService.UpdateAsync(id, request);

            if (item == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = $"Item with ID {id} was not found.",
                    Data = null,
                    TraceId = HttpContext.TraceIdentifier
                });
            }

            return Ok(new ApiResponse<ItemResponse>
            {
                StatusCode = StatusCodes.Status200OK,
                Message = "Item updated successfully.",
                Data = item,
                TraceId = HttpContext.TraceIdentifier
            });
        }

        // DELETE: api/v1/items/1
        [HttpDelete("items/{id:int}")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var deleted = await _itemService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new ApiResponse<object>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = $"Item with ID {id} was not found.",
                    Data = null,
                    TraceId = HttpContext.TraceIdentifier
                });
            }

            return NoContent();
        }
    }
}