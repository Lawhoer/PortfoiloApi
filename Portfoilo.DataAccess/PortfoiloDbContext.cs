using Microsoft.EntityFrameworkCore;
using Portfoilo.Entities;

namespace Portfoilo.DataAccess
{
	public class PortfoiloDbContext : DbContext
	{
		// 1. ADIM: Dışarıdan gelen ayarları kabul eden Constructor
		public PortfoiloDbContext(DbContextOptions<PortfoiloDbContext> options) : base(options)
		{
		}

		// 2. ADIM: OnConfiguring'i artık silebiliriz çünkü ayarlar Program.cs'ten gelecek.
		// Ama istersen boş bırakabilirsin veya tamamen kaldırabilirsin.

		public DbSet<Admin> Admins { get; set; }
		public DbSet<Profile> Profiles { get; set; }
		public DbSet<Career> Careers { get; set; }
		public DbSet<Stat> Stats { get; set; }
		public DbSet<Project> Projects { get; set; }
		public DbSet<ProjectImage> ProjectImages { get; set; }
		public DbSet<Social> Socials { get; set; }
		public DbSet<Playlist> Playlists { get; set; }
		public DbSet<ContactMessage> ContactMessages { get; set; }
		public DbSet<UploadedFile> UploadedFiles { get; set; }
	public DbSet<PageEvent> PageEvents { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<PageEvent>()
			.Property(e => e.EventType)
			.HasConversion<string>();

		modelBuilder.Entity<PageEvent>()
			.HasOne(e => e.Project)
			.WithMany()
			.HasForeignKey(e => e.ProjectId)
			.OnDelete(DeleteBehavior.SetNull);

		modelBuilder.Entity<PageEvent>()
			.HasOne(e => e.Social)
			.WithMany()
			.HasForeignKey(e => e.SocialId)
			.OnDelete(DeleteBehavior.ClientSetNull);
	}
	}
}
