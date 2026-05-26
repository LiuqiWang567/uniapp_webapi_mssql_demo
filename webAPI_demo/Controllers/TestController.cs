using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using webAPI_demo.Models;

namespace webAPI_demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        // 数据库
        private readonly AppDbContext _db = new AppDbContext();

        // 从数据库查询所有用户
        [HttpGet("GetUsers")]
        public IActionResult GetUsers()
        {
            var list = _db.Users.ToList();
            return Ok(list);
        }

        // 新增用户到数据库
        [HttpPost("AddUser")]
        public IActionResult AddUser(string name, int age, string phone)
        {
            var user = new User
            {
                Name = name,
                Age = age,
                Phone = phone
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            return Ok("新增成功！");
        }
    }
}