using System;
using System.Threading;
using System.Threading.Tasks;
using InventoryService.Application.DTOs;
using InventoryService.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryService.Api.Controllers
{
    [ApiController]
    [Route("api/inventory-items")]
    [Produces("application/json")]
    public class InventoryItemsController : ControllerBase
    {
        private readonly IInventoryItemService _service;

        public InventoryItemsController(IInventoryItemService service)
        {
            _service = service;
        }

        /// <summary>Create a new inventory item.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ItemResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ItemResponse>> Create(
            [FromBody] CreateItemRequest request,
            CancellationToken cancellationToken)
        {
            var created = await _service.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.ItemId }, created);
        }

        /// <summary>Get a single inventory item by id.</summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ItemResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ItemResponse>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var item = await _service.GetByIdAsync(id, cancellationToken);
            return Ok(item);
        }

        /// <summary>List inventory items. Pagination (pageNumber/pageSize) is optional;
        /// omit both to receive the full matching list.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<ItemResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<ItemResponse>>> List(
            [FromQuery] int? pageNumber,
            [FromQuery] int? pageSize,
            [FromQuery] string? category,
            [FromQuery] bool? isActive,
            CancellationToken cancellationToken)
        {
            var query = new ListItemsQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Category = category,
                IsActive = isActive
            };

            var result = await _service.ListAsync(query, cancellationToken);
            return Ok(result);
        }

        /// <summary>Update an existing inventory item.</summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ItemResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ItemResponse>> Update(
            Guid id,
            [FromBody] UpdateItemRequest request,
            CancellationToken cancellationToken)
        {
            var updated = await _service.UpdateAsync(id, request, cancellationToken);
            return Ok(updated);
        }

        /// <summary>Soft delete an inventory item (sets IsActive = false; the row is retained).</summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SoftDelete(Guid id, CancellationToken cancellationToken)
        {
            await _service.SoftDeleteAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
