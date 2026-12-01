using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.Common;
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
    public async Task<IActionResult> CreateMenu(
        CreateMenuRequestDto request)
    {
        var result = await _menuService.CreateMenuAsync(request);

        if (!result.Success)
        {
            return MapErrorResponse<MenuResponseDto>(result);
        }

        return StatusCode(
            StatusCodes.Status201Created,
            ApiResponse<MenuResponseDto>.Ok(
                result.Data!,
                result.Message));
    }

    // Get all menus - Any authenticated user
    [HttpGet]
    public async Task<IActionResult> GetAllMenus()
    {
        var result = await _menuService.GetAllMenusAsync();

        if (!result.Success)
        {
            return MapErrorResponse<List<MenuResponseDto>>(result);
        }

        return Ok(ApiResponse<List<MenuResponseDto>>.Ok(
            result.Data!,
            result.Message));
    }

    // Get menu by ID - Any authenticated user
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetMenuById(long id)
    {
        var result = await _menuService.GetMenuByIdAsync(id);

        if (!result.Success)
        {
            return MapErrorResponse<MenuResponseDto>(result);
        }

        return Ok(ApiResponse<MenuResponseDto>.Ok(
            result.Data!,
            result.Message));
    }

    // Update menu - Developer only
    [HttpPut("{id:long}")]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> UpdateMenu(
        long id,
        UpdateMenuRequestDto request)
    {
        var result = await _menuService.UpdateMenuAsync(id, request);

        if (!result.Success)
        {
            return MapErrorResponse<MenuResponseDto>(result);
        }

        return Ok(ApiResponse<MenuResponseDto>.Ok(
            result.Data!,
            result.Message));
    }

    // Activate / Deactivate menu - Developer only
    [HttpPatch("{id:long}/status")]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> UpdateMenuStatus(
        long id,
        UpdateMenuStatusRequestDto request)
    {
        var result = await _menuService.UpdateMenuStatusAsync(
            id,
            request.IsActive);

        if (!result.Success)
        {
            return MapErrorResponse<bool>(result);
        }

        return Ok(ApiResponse<bool>.Ok(
            result.Data!,
            result.Message));
    }

    private IActionResult MapErrorResponse<T>(ServiceResult<T> result)
    {
        var response = ApiResponse<T>.Fail(result.Message);

        return result.ErrorType switch
        {
            ServiceErrorType.Validation => BadRequest(response),
            ServiceErrorType.NotFound => NotFound(response),
            ServiceErrorType.Conflict => Conflict(response),
            ServiceErrorType.Unauthorized => Unauthorized(response),
            _ => StatusCode(
                StatusCodes.Status500InternalServerError,
                response)
        };
    }
}
