using Microsoft.AspNetCore.Mvc;
using Smart_X_system_API.Models;
using Smart_X_system_API.Services;

namespace Smart_X_system_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeploymentController : ControllerBase
    {
        private readonly DeploymentValidationService
            _deploymentValidationService;

        public DeploymentController(
            DeploymentValidationService deploymentValidationService)
        {
            _deploymentValidationService =
                deploymentValidationService;
        }

        [HttpPost("validate")]
        public IActionResult ValidateDeployment(
            DeploymentNode rootNode)
        {
            if (rootNode == null)
            {
                return BadRequest(new
                {
                    message = "Deployment structure is required."
                });
            }

            var results =
                _deploymentValidationService
                    .ValidateDeployment(rootNode);

            return Ok(new
            {
                rootNode = rootNode.Name,
                validationResults = results,
                nodeCount = results.Count
            });
        }
    }
}