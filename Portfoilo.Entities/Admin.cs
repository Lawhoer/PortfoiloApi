using Portfoilo.Entities.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfoilo.Entities
{
	public class Admin : IEntity
	{
		[Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Primary Key with auto-increment
		public int Id { get; set; }
		[Required]
		public string Username { get; set; } = string.Empty;
		[Required]
		public string Password_hash { get; set; } = string.Empty;

	}
}
