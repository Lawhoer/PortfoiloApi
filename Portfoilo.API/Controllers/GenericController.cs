using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfoilo.Business.Abstract;

namespace Portfoilo.API.Controllers
{
	[ApiController]
	public abstract class GenericController<TDto, TCreateDto, TUpdateDto> : ControllerBase
		where TDto : class
		where TCreateDto : class
		where TUpdateDto : class
	{
		protected readonly IGenericService<TDto, TCreateDto, TUpdateDto> _service;

		public GenericController(IGenericService<TDto, TCreateDto, TUpdateDto> service)
		{
			_service = service;
		}

		// ========== OKUMA ÝÞLEMLERÝ (Herkese Açýk) ==========

		/// <summary>
		/// Get all entities
		/// </summary>
		[HttpGet]
		public virtual async Task<IActionResult> GetAll()
		{
			var result = await _service.GetAllAsync();
			return Ok(result);
		}

		/// <summary>
		/// Get entity by ID
		/// </summary>
		[HttpGet("{id}")]
		public virtual async Task<IActionResult> GetById(int id)
		{
			var result = await _service.GetByIdAsync(id);
			return Ok(result);
		}

		// ========== YAZMA ÝÞLEMLERÝ (Korumalý) ==========

		/// <summary>
		/// Add a new entity (Requires authentication)
		/// </summary>
		[HttpPost]
		//[Authorize]
		public virtual async Task<IActionResult> Add([FromBody] TCreateDto createDto)
		{
			var created = await _service.AddAsync(createDto);
			return CreatedAtAction(nameof(GetById), new { id = (created as dynamic).Id }, created);
		}

		/// <summary>
		/// Update an existing entity (Requires authentication)
		/// </summary>
		[HttpPut("{id}")]
		//[Authorize]
		public virtual async Task<IActionResult> Update(int id, [FromBody] TUpdateDto updateDto)
		{
			var updated = await _service.UpdateAsync(id, updateDto);
			return Ok(updated);
		}

		/// <summary>
		/// Delete an entity by ID (Requires authentication)
		/// </summary>
		[HttpDelete("{id}")]
		//[Authorize]
		public virtual async Task<IActionResult> Delete(int id)
		{
			await _service.DeleteAsync(id);
			return NoContent();
		}
	}
}
