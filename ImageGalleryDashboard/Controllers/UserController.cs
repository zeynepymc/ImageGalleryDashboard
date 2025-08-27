using Microsoft.AspNetCore.Mvc;
using ImageGalleryDashboard.Repositories;

namespace ImageGalleryDashboard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UsersRepository _usersRepo;

        public UsersController(UsersRepository usersRepo)
        {
            _usersRepo = usersRepo;
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] object jsonData)
        {
            bool success = await _usersRepo.InsertUserAsync(jsonData.ToString());
            if (!success)
                return BadRequest("Veri şemaya uygun değil.");

            return Ok("Kullanıcı eklendi.");
        }
    }
}
