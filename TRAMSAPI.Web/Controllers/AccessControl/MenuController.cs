using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs;
using TRAMSAPI.Application.DTOs.Menu;
using TRAMSAPI.Application.Interfaces;

namespace TRAMSAPI.Web.Controllers.AccessControl;

[ApiController]
[Route("api/menus")]
[Authorize]
public class MenuController : ControllerBase
{
    private readonly IMenuService _menuService;

    public MenuController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    // Create menu - Developer only
    [HttpPost]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> CreateMenu(CreateMenuRequestDto request)
    {
        try
        {
            var result = await _menuService.CreateMenuAsync(request);

            return StatusCode(StatusCodes.Status201Created,
                new ApiResponseDto<MenuResponseDto>
                {
                    StatusCode = StatusCodes.Status201Created,
                    Data = result,
                    Message = "Menu created successfully."
                });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ApiResponseDto<object>
            {
                StatusCode = StatusCodes.Status409Conflict,
                Data = null,
                Message = ex.Message
            });
        }
    }

    // Get all menus - Any authenticated user
    [HttpGet]
    public async Task<IActionResult> GetAllMenus()
    {
        var result = await _menuService.GetAllMenusAsync();

        return Ok(new ApiResponseDto<List<MenuResponseDto>>
        {
            StatusCode = StatusCodes.Status200OK,
            Data = result,
            Message = "Menus retrieved successfully."
        });
    }

    // Get menu by ID - Any authenticated user
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetMenuById(long id)
    {
        var result = await _menuService.GetMenuByIdAsync(id);

        if (result == null)
        {
            return NotFound(new ApiResponseDto<object>
            {
                StatusCode = StatusCodes.Status404NotFound,
                Data = null,
                Message = "Menu not found."
            });
        }

        return Ok(new ApiResponseDto<MenuResponseDto>
        {
            StatusCode = StatusCodes.Status200OK,
            Data = result,
            Message = "Menu retrieved successfully."
        });
    }

    // Update menu - Developer only
    [HttpPut("{id:long}")]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> UpdateMenu(
        long id, UpdateMenuRequestDto request)
    {
        try
        {
            var result = await _menuService.UpdateMenuAsync(id, request);

            if (result == null)
            {
                return NotFound(new ApiResponseDto<object>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Data = null,
                    Message = "Menu not found."
                });
            }

            return Ok(new ApiResponseDto<MenuResponseDto>
            {
                StatusCode = StatusCodes.Status200OK,
                Data = result,
                Message = "Menu updated successfully."
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ApiResponseDto<object>
            {
                StatusCode = StatusCodes.Status409Conflict,
                Data = null,
                Message = ex.Message
            });
        }
    }

    // Activate / Deactivate menu - Developer only
    [HttpPatch("{id:long}/status")]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> UpdateMenuStatus(
        long id, UpdateMenuStatusRequestDto request)
    {
        var result = await _menuService.UpdateMenuStatusAsync(
            id, request.IsActive);

        if (!result)
        {
            return NotFound(new ApiResponseDto<object>
            {
                StatusCode = StatusCodes.Status404NotFound,
                Data = null,
                Message = "Menu not found."
            });
        }

        return Ok(new ApiResponseDto<object>
        {
            StatusCode = StatusCodes.Status200OK,
            Data = null,
            Message = request.IsActive
                ? "Menu activated successfully."
                : "Menu deactivated successfully."
        });
    }
}
