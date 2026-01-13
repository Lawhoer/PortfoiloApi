using Microsoft.AspNetCore.Mvc;
using Portfoilo.Business.Abstract;
using Portfoilo.Entities.Abstract;

namespace Portfoilo.API.Controllers
{
	[ApiController]
	public abstract class GenericController<T> : ControllerBase where T : class, IEntity
	{
		private readonly IGenericService<T> _service;

		public GenericController(IGenericService<T> service)
		{
			_service = service;
		}

		/// <summary>
		/// Get all entities
		/// </summary>
		/// <returns></returns>
		[HttpGet()]
		public virtual async Task<IActionResult> GetAll()
		{
			var result = await _service.GetAllAsync();
			return Ok(result);
		}

		/// <summary>
		/// Get entity by ID
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		[HttpGet("{id}")]
		public virtual async Task<IActionResult> GetById(int id)
		{
			var result = await _service.GetByIdAsync(id);
			return Ok(result);
		}

		/// <summary>
		/// Add a new entity
		/// </summary>
		/// <param name="entity"></param>
		/// <returns></returns>
		[HttpPost()]
		public virtual async Task<IActionResult> Add([FromBody] T entity)
		{
			var created = await _service.AddAsync(entity);
			return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
		}

		/// <summary>
		/// Update an existing entity
		/// </summary>
		/// <param name="entity"></param>
		/// <returns></returns>
		[HttpPut()]
		public virtual async Task<IActionResult> Update([FromBody] T entity)
		{
			var updated = await _service.UpdateAsync(entity);
			return Ok(updated);
		}

		/// <summary>
		/// Delete an entity by ID
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		[HttpDelete("{id}")]
		public virtual async Task<IActionResult> Delete(int id)
		{
			await _service.DeleteAsync(id);
			return Ok(); // Silindi (200)
		}
	}
}
