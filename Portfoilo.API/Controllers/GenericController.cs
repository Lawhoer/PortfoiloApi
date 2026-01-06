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
			if (result != null)
			{
				return Ok(result);
			}
			return NotFound();
		}

		/// <summary>
		/// Add a new entity
		/// </summary>
		/// <param name="entity"></param>
		/// <returns></returns>
		[HttpPost()]
		public virtual async Task<IActionResult> Add([FromBody] T entity)
		{
			try
			{
				var created = await _service.AddAsync(entity);
				return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
			}
			catch (Exception ex)
			{
				return BadRequest(new { message = ex.Message });
			}
			
		}

		/// <summary>
		/// Update an existing entity
		/// </summary>
		/// <param name="entity"></param>
		/// <returns></returns>
		[HttpPut()]
		public virtual async Task<IActionResult> Update([FromBody] T entity)
		{
			try
			{
				var updated = await _service.UpdateAsync(entity);

				if (updated == null)
					return NotFound("Güncellenecek kayýt bulunamadý.");

				return Ok(updated);
			}
			catch (Exception ex)
			{
				// Business katmanýndan fýrlattýðýmýz mesajý kullanýcýya gösteriyoruz.
				// Artýk 500 yerine 400 hatasý ve anlamlý bir mesaj dönecek.
				return BadRequest(new { message = ex.Message });
			}
		}

		/// <summary>
		/// Delete an entity by ID
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		[HttpDelete("{id}")]
		public virtual async Task<IActionResult> Delete(int id)
		{
			var result = await _service.DeleteAsync(id);
			if (result)
			{
				return Ok(); // Silindi (200)
			}

			return NotFound($"{id} numaralý kayýt bulunamadý."); // Yoktu (404)
		}
	}
}
