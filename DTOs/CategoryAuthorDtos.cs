using System.ComponentModel.DataAnnotations;

namespace BookStoreAPI.DTOs;

public class CategoryResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class CategoryCreateDto
{
    [Required, MinLength(1)]
    public string Name { get; set; } = string.Empty;
}

public class AuthorResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class AuthorCreateDto
{
    [Required, MinLength(1)]
    public string Name { get; set; } = string.Empty;
}
