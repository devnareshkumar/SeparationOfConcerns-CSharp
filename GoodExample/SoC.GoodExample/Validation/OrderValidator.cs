using SoC.GoodExample.Models;

namespace SoC.GoodExample.Validation
{
    // ✅ GOOD: Dedicated class for order validation
    // Single Responsibility: Validate orders
    public class OrderValidator
    {
        public ValidationResult Validate(Order order)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(order.CustomerName))
                errors.Add("Customer name is required");

            if (string.IsNullOrWhiteSpace(order.CustomerEmail) || !order.CustomerEmail.Contains("@"))
                errors.Add("Valid email is required");

            if (order.Items == null || order.Items.Count == 0)
                errors.Add("Order must have at least one item");

            foreach (var item in order.Items ?? new List<OrderItem>())
            {
                if (item.Quantity <= 0)
                    errors.Add($"Quantity for {item.ProductName} must be greater than zero");

                if (item.UnitPrice <= 0)
                    errors.Add($"Unit price for {item.ProductName} must be greater than zero");
            }

            return new ValidationResult
            {
                IsValid = errors.Count == 0,
                Errors = errors
            };
        }
    }

    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = new List<string>();

        public string GetErrorMessage() => string.Join(", ", Errors);
    }
}
