namespace Smart_X_system_API.Models
{
    public class DeploymentNode
    {
        public string Name { get; set; } = string.Empty;

        public string NodeType { get; set; } = string.Empty;

        public bool IsConfigured { get; set; }

        public List<DeploymentNode> Children { get; set; } = new();
    }
}