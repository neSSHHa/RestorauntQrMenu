using DataAccess.Data;
using DataAccess.DbInisializer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Models.Models;
using Utility;
using Type = Models.Models.Type;




namespace DataAccess.DbInisializer
{
	public class DbInitializer : IDbInitializer
	{

		private readonly UserManager<ApplicationUser> _userManager;
		private readonly RoleManager<IdentityRole> _roleManager;
		private readonly ApplicationDbContext _db;


		public DbInitializer(
			UserManager<ApplicationUser> userManager,
			RoleManager<IdentityRole> roleManager,
			ApplicationDbContext db
			)
		{
			_userManager = userManager;
			_roleManager = roleManager;
			_db = db;

		}

		public void Initialize()
		{
			const string adminEmail = "admin@vertigocaffe.local";
			const string adminPassword = "Admin123!";
			const string adminImage = @"\images\default.jpg";

			// add migration if they arent all applied
			try
			{
				if (_db.Database.GetPendingMigrations().Count() > 0)
				{
					_db.Database.Migrate();
				}
			}
			catch (Exception ex)
			{

			}

			// add types
			if (!_db.Types.Any())
			{
				_db.Types.Add(new Type()
				{
					Name = "Kategorija"
				});
				_db.Types.Add(new Type()
				{
					Name = "Proizvod"
				});
				_db.Types.Add(new Type()
				{
					Name = "Dodatak"
				});
				_db.SaveChanges();
			}


			// add roles
			if (!_roleManager.RoleExistsAsync(StaticDetails.ROLE_ADMIN).GetAwaiter().GetResult())
			{
				_roleManager.CreateAsync(new IdentityRole(StaticDetails.ROLE_ADMIN)).GetAwaiter().GetResult();
			}
			if (!_roleManager.RoleExistsAsync(StaticDetails.ROLE_MODERATOR).GetAwaiter().GetResult())
			{
				_roleManager.CreateAsync(new IdentityRole(StaticDetails.ROLE_MODERATOR)).GetAwaiter().GetResult();
			}

			// ensure default admin user exists
			ApplicationUser user = _db.Users.FirstOrDefault(x => x.Email == adminEmail);
			if (user == null)
			{
				var createResult = _userManager.CreateAsync(new ApplicationUser
				{
					UserName = adminEmail,
					Email = adminEmail,
					EmailConfirmed = true,
					PhoneNumberConfirmed = true,
					Image = adminImage
				}, adminPassword).GetAwaiter().GetResult();

				if (createResult.Succeeded)
				{
					user = _db.Users.FirstOrDefault(x => x.Email == adminEmail);
				}
			}

			if (user != null && !_userManager.IsInRoleAsync(user, StaticDetails.ROLE_ADMIN).GetAwaiter().GetResult())
			{
				_userManager.AddToRoleAsync(user, StaticDetails.ROLE_ADMIN).GetAwaiter().GetResult();
			}
			return;



		}
	}
}