using SoC.GoodExample.Models;
using SoC.GoodExample.DataAccess;
using SoC.GoodExample.Validation;
using SoC.GoodExample.Infrastructure;

namespace SoC.GoodExample.BusinessLogic
{
    // ✅ GOOD: Service contains ONLY business logic
    // Single Responsibility: Process orders according to business rules
    public class OrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly OrderValidator _validator;
        private readonly IEmailService _emailService;
        private readonly IProductRepository _productRepository;

        public OrderService(
            IOrderRepository orderRepository,
            OrderValidator validator,
            IEmailService emailService,
            IProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _validator = validator;
            _emailService = emailService;
            _productRepository = productRepository;
        }

        public OrderResult ProcessOrder(Order order)
        {
            // 1. Validate
            var validationResult = _validator.Validate(order);
            if (!validationResult.IsValid)
            {
                return OrderResult.Failed(validationResult.GetErrorMessage());
            }

            // 2. Apply business rules
            CalculateOrderTotal(order);

            // 3. Check stock availability
            foreach (var item in order.Items)
            {
                if (!_productRepository.HasSufficientStock(item.ProductId, item.Quantity))
                {
                    return OrderResult.Failed($"Insufficient stock for {item.ProductName}");
                }
            }

            // 4. Set order metadata
            order.OrderDate = DateTime.Now;
            order.Status = "Pending";

            // 5. Save order
            var orderId = _orderRepository.Save(order);

            // 6. Update inventory
            foreach (var item in order.Items)
            {
                _productRepository.UpdateStock(item.ProductId, -item.Quantity);
            }

            // 7. Send confirmation
            _emailService.SendOrderConfirmation(order);

            return OrderResult.Success(orderId, order.TotalAmount);
        }

        private void CalculateOrderTotal(Order order)
        {
            decimal total = 0;

            foreach (var item in order.Items)
            {
                // Business Rule: 10% discount for bulk orders (10+ units)
                if (item.Quantity >= 10)
                {
                    total += item.Quantity * item.UnitPrice * 0.9m;
                }
                else
                {
                    total += item.Quantity * item.UnitPrice;
                }
            }

            // Business Rule: Free shipping for orders over $100
            if (total < 100)
            {
                total += 15; // Shipping fee
            }

            order.TotalAmount = total;
        }

        public Order GetOrderDetails(int orderId)
        {
            return _orderRepository.GetById(orderId);
        }
    }

    // Result object for clean responses
    public class OrderResult
    {
        public bool IsSuccess { get; set; }
        public int OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public string ErrorMessage { get; set; }

        public static OrderResult Success(int orderId, decimal total)
        {
            return new OrderResult
            {
                IsSuccess = true,
                OrderId = orderId,
                TotalAmount = total
            };
        }

        public static OrderResult Failed(string error)
        {
            return new OrderResult
            {
                IsSuccess = false,
                ErrorMessage = error
            };
        }
    }
}
