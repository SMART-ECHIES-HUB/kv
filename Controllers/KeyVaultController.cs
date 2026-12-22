using kv.Services;
using Microsoft.AspNetCore.Mvc;

namespace kv.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KeyVaultController : ControllerBase
    {
        private readonly KeyVaultService _keyVault;

        public KeyVaultController(KeyVaultService keyVault)
        {
            _keyVault = keyVault;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok("App Running!");
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetSecret(string name)
        {
            var value = await _keyVault.GetSecretAsync(name);

            return Ok(new { SecretValue = value });
        }
    }
}
