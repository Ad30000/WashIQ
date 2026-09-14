using Smart_X_system_API.Models;
using System.Xml.Linq;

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

        // Microsoft,(n.d)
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

            // Microsoft,(n.d)
            foreach (var child in node.Children)
            {
                ValidateNode(child, validationResults);
            }
        }
    }
}

//Title: Recursive Iterations in C#
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/archive/msdn-magazine/2006/vs-2005-guided-tour/csharp-coding-with-anonymous-methods-iterators-and-partial-classes?utm_source=chatgpt.com
