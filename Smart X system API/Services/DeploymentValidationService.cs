using Smart_X_system_API.Models;

namespace Smart_X_system_API.Services
{
    public class DeploymentValidationService
    {
        public List<string> ValidateDeployment(
            DeploymentNode node)
        {
            var validationResults = new List<string>();

            ValidateNode(node, validationResults);

            return validationResults;
        }

        private void ValidateNode(
            DeploymentNode node,
            List<string> validationResults)
        {
            if (!node.IsConfigured)
            {
                validationResults.Add(
                    $"{node.NodeType} '{node.Name}' is not configured.");
            }
            else
            {
                validationResults.Add(
                    $"{node.NodeType} '{node.Name}' is configured.");
            }

            foreach (var child in node.Children)
            {
                ValidateNode(child, validationResults);
            }
        }
    }
}