using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Menu;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.AccessControl;

[Route("api/menus")]
public class MenuController : ApiControllerBase
{
    private readonly IMenuService _menuService;

    public MenuController(IMenuService menuService, ICurrentUser currentUser)
        : base(currentUser)
    {
        _menuService = menuService;
    }

    [HttpPost]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> CreateMenu([FromBody] CreateMenuRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _menuService.CreateMenuAsync(request, cancellationToken);
        return CreatedFromServiceResult(result, nameof(GetMenuById), new { id = result.Data?.MenuId });
    }

    [HttpGet]
    public async Task<IActionResult> GetAllMenus([FromQuery] PaginationFilterDto filter, CancellationToken cancellationToken)
    {
        var result = await _menuService.GetAllMenusAsync(filter, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetMenuById(long id, CancellationToken cancellationToken)
    {
        var result = await _menuService.GetMenuByIdAsync(id, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> UpdateMenu(long id, [FromBody] UpdateMenuRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _menuService.UpdateMenuAsync(id, request, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpPatch("{id:long}/status")]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> UpdateMenuStatus(
        long id,
        [FromBody] UpdateMenuStatusRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _menuService.UpdateMenuStatusAsync(id, request.IsActive, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpDelete("{id:long}")]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> DeleteMenu(long id, CancellationToken cancellationToken)
    {
        var result = await _menuService.DeleteMenuAsync(id, cancellationToken);
        return FromServiceResult(result);
    }
}
