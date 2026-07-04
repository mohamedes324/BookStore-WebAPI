using BookStoreAPI.DTOs;

namespace BookStoreAPI.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
}

public interface IBookService
{
    Task<PagedResultDto<BookResponseDto>> GetBooksAsync(BookQueryDto query);
    Task<BookResponseDto?> GetBookByIdAsync(int id);
    Task<BookResponseDto> CreateBookAsync(BookCreateDto dto);
    Task<BookResponseDto?> UpdateBookAsync(int id, BookUpdateDto dto);
    Task<bool> DeleteBookAsync(int id);
}

public interface ICategoryService
{
    Task<List<CategoryResponseDto>> GetAllAsync();
    Task<CategoryResponseDto?> GetByIdAsync(int id);
    Task<CategoryResponseDto> CreateAsync(CategoryCreateDto dto);
    Task<CategoryResponseDto?> UpdateAsync(int id, CategoryCreateDto dto);
    Task<bool> DeleteAsync(int id);
}

public interface IAuthorService
{
    Task<List<AuthorResponseDto>> GetAllAsync();
    Task<AuthorResponseDto?> GetByIdAsync(int id);
    Task<AuthorResponseDto> CreateAsync(AuthorCreateDto dto);
    Task<AuthorResponseDto?> UpdateAsync(int id, AuthorCreateDto dto);
    Task<bool> DeleteAsync(int id);
}

public interface IOrderService
{
    Task<OrderResponseDto?> PlaceOrderAsync(string userId, PlaceOrderDto dto);
    Task<List<OrderResponseDto>> GetMyOrdersAsync(string userId);
    Task<List<OrderResponseDto>> GetAllOrdersAsync();
}
