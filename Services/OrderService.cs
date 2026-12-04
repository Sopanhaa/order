using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using order.service.Data;
using order.service.DTOs;
using order.service.Models;
using order.service.Observability;

namespace order.service.Services;

public sealed class OrderService(
    OrderDbContext dbContext,
    ILogger<OrderService> logger)
{
    public async Task<IReadOnlyList<OrderResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        using var activity = OrderTelemetry.Source.StartActivity("orders.get_all");
        logger.LogDebug("Retrieving all orders");

        var orders = await dbContext.Orders
            .AsNoTracking()
            .OrderByDescending(order => order.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        activity?.SetTag("order.count", orders.Count);
        logger.LogDebug("Retrieved {OrderCount} orders", orders.Count);
        return orders.Select(ToResponse).ToList();
    }

    public async Task<OrderResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        using var activity = OrderTelemetry.Source.StartActivity("orders.get_by_id");
        activity?.SetTag("order.id", id);
        logger.LogDebug("Retrieving order {OrderId}", id);

        var order = await dbContext.Orders
            .AsNoTracking()
            .SingleOrDefaultAsync(order => order.Id == id, cancellationToken);

        activity?.SetTag("order.found", order is not null);

        if (order is null)
        {
            logger.LogWarning("Order {OrderId} was not found", id);
            return null;
        }

        logger.LogDebug("Retrieved order {OrderId}", id);
        return ToResponse(order);
    }

    public async Task<OrderResponse> CreateAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var startedAt = Stopwatch.GetTimestamp();
        using var activity = OrderTelemetry.Source.StartActivity("orders.create");
        logger.LogDebug(
            "Creating an order for product {ProductName} with quantity {Quantity}",
            request.ProductName,
            request.Quantity);

        var order = new Order
        {
            CustomerName = request.CustomerName.Trim(),
            ProductName = request.ProductName.Trim(),
            Quantity = request.Quantity,
            UnitPrice = request.UnitPrice,
            TotalAmount = request.Quantity * request.UnitPrice,
            Status = "Pending",
            CreatedAtUtc = DateTime.UtcNow
        };

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync(cancellationToken);
        OrderTelemetry.RecordOrderCreation(Stopwatch.GetElapsedTime(startedAt));

        activity?.SetTag("order.id", order.Id);
        activity?.SetTag("order.total_amount", order.TotalAmount);
        activity?.SetTag("order.status", order.Status);

        logger.LogInformation(
            "Created order {OrderId} with total amount {TotalAmount}",
            order.Id,
            order.TotalAmount);

        return ToResponse(order);
    }

    public async Task<OrderResponse?> UpdateAsync(
        int id,
        UpdateOrderRequest request,
        CancellationToken cancellationToken)
    {
        using var activity = OrderTelemetry.Source.StartActivity("orders.update");
        activity?.SetTag("order.id", id);
        logger.LogDebug("Updating order {OrderId}", id);

        var order = await dbContext.Orders
            .SingleOrDefaultAsync(order => order.Id == id, cancellationToken);

        activity?.SetTag("order.found", order is not null);

        if (order is null)
        {
            logger.LogWarning("Cannot update order {OrderId} because it was not found", id);
            return null;
        }

        order.CustomerName = request.CustomerName.Trim();
        order.ProductName = request.ProductName.Trim();
        order.Quantity = request.Quantity;
        order.UnitPrice = request.UnitPrice;
        order.TotalAmount = request.Quantity * request.UnitPrice;
        order.Status = request.Status;
        order.UpdatedAtUtc = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);

        activity?.SetTag("order.status", order.Status);
        logger.LogInformation("Updated order {OrderId} with status {Status}", order.Id, order.Status);
        return ToResponse(order);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        using var activity = OrderTelemetry.Source.StartActivity("orders.delete");
        activity?.SetTag("order.id", id);
        logger.LogDebug("Deleting order {OrderId}", id);

        var order = await dbContext.Orders
            .SingleOrDefaultAsync(order => order.Id == id, cancellationToken);

        activity?.SetTag("order.found", order is not null);

        if (order is null)
        {
            logger.LogWarning("Cannot delete order {OrderId} because it was not found", id);
            return false;
        }

        dbContext.Orders.Remove(order);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Deleted order {OrderId}", id);
        return true;
    }

    private static OrderResponse ToResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            CustomerName = order.CustomerName,
            ProductName = order.ProductName,
            Quantity = order.Quantity,
            UnitPrice = order.UnitPrice,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            CreatedAtUtc = order.CreatedAtUtc,
            UpdatedAtUtc = order.UpdatedAtUtc
        };
    }
}
