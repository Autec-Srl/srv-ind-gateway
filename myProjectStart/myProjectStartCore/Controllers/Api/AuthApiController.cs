using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;

namespace myProjectStartCore.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [CodeAuthorize(Role.USER)]
    public class AuthApiController : ControllerBase
    {
        private readonly AppDbContext _db;

        public AuthApiController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Get(string id)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest();

            id = id.Replace("_", "\\");

            var user = _db.AppUser
                .Include(u => u.AppUserRole)
                .SingleOrDefault(x => x.UserID == id);
            if (user == null) return NotFound();
            var listAuth = user.AppUserRole
                .Where(r => r.isEnabled)
                .Select(x => x.RoleID)
                .Distinct()
                .ToList();
            return Ok(listAuth);
        }
    }
}
