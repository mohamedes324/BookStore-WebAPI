using BookStoreAPI.Data;
using BookStoreAPI.DTOs;
using BookStoreAPI.Interfaces;
using BookStoreAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStoreAPI.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;
    private readonly ILogger<OrderService> _logger;

    public OrderService(AppDbContext db, ILogger<OrderService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<OrderResponseDto?> PlaceOrderAsync(string userId, PlaceOrderDto dto)
    {
        var bookIds = dto.Items.Select(i => i.BookId).ToList();
        var books = await _db.Books.Where(b => bookIds.Contains(b.Id)).ToListAsync();

        if (books.Count != bookIds.Count)
            return null;

        var order = new Order
        {
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            Items = dto.Items.Select(i =>
            {
                var book = books.First(b => b.Id == i.BookId);
                return new OrderItem
                {
                    BookId = i.BookId,
                    Quantity = i.Quantity,
                    PriceAtPurchase = book.Price
                };
            }).ToList()
        };

        order.TotalAmount = order.Items.Sum(i => i.PriceAtPurchase * i.Quantity);

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Order {OrderId} placed by user {UserId}", order.Id, userId);

        return await GetOrderDtoAsync(order.Id);
    }

    public async Task<List<OrderResponseDto>> GetMyOrdersAsync(string userId)
    {
        var orders = await _db.Orders.AsNoTracking()
            .Where(o => o.UserId == userId)
            .Include(o => o.User)
            .Include(o => o.Items).ThenInclude(i => i.Book)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return orders.Select(ToDto).ToList();
    }

    public async Task<List<OrderResponseDto>> GetAllOrdersAsync()
    {
        var orders = await _db.Orders.AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Items).ThenInclude(i => i.Book)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return orders.Select(ToDto).ToList();
    }

    private async Task<OrderResponseDto?> GetOrderDtoAsync(int orderId)
    {
        var order = await _db.Orders.AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Items).ThenInclude(i => i.Book)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        return order == null ? null : ToDto(order);
    }

    private static OrderResponseDto ToDto(Order o) => new()
    {
        Id = o.Id,
        CreatedAt = o.CreatedAt,
        TotalAmount = o.TotalAmount,
        CustomerName = o.User?.FullName ?? string.Empty,
        CustomerEmail = o.User?.Email ?? string.Empty,
        Items = o.Items.Select(i => new OrderItemResponseDto
        {
            BookId = i.BookId,
            BookTitle = i.Book?.Title ?? string.Empty,
            Quantity = i.Quantity,
            PriceAtPurchase = i.PriceAtPurchase
        }).ToList()
    };
}
