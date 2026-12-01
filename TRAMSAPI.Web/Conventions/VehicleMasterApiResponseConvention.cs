using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using TRAMSAPI.Application.DTOs;

namespace TRAMSAPI.Web.Conventions;

public sealed class VehicleMasterApiResponseConvention : IApplicationModelConvention
{
    private const string ControllerNamespace = "TRAMSAPI.Web.Controllers.VehicleMaster";

    private static readonly IReadOnlyDictionary<string, Type> ResponseDtoTypes =
        new Dictionary<string, Type>
        {
            ["FuelTypes"] = typeof(FuelTypeResponseDto),
            ["VehicleBrands"] = typeof(VehicleBrandResponseDto),
            ["VehicleCategories"] = typeof(VehicleCategoryResponseDto),
            ["VehicleTypes"] = typeof(VehicleTypeResponseDto),
            ["Vehicles"] = typeof(VehicleResponseDto)
        };

    public void Apply(ApplicationModel application)
    {
        foreach (var controller in application.Controllers)
        {
            if (controller.ControllerType.Namespace != ControllerNamespace ||
                !ResponseDtoTypes.TryGetValue(controller.ControllerName, out var responseDtoType))
            {
                continue;
            }

            foreach (var action in controller.Actions)
            {
                foreach (var response in GetResponses(controller.ControllerName, action.ActionName, responseDtoType))
                {
                    action.Filters.Add(response);
                }
            }
        }
    }

    private static IReadOnlyList<ProducesResponseTypeAttribute> GetResponses(
        string controllerName,
        string actionName,
        Type responseDtoType)
    {
        return actionName switch
        {
            "Create" => controllerName is "VehicleTypes" or "Vehicles"
                ?
                [
                    TypedResponse(responseDtoType, StatusCodes.Status201Created),
                    StatusResponse(StatusCodes.Status400BadRequest),
                    StatusResponse(StatusCodes.Status404NotFound),
                    StatusResponse(StatusCodes.Status409Conflict)
                ]
                :
                [
                    TypedResponse(responseDtoType, StatusCodes.Status201Created),
                    StatusResponse(StatusCodes.Status400BadRequest),
                    StatusResponse(StatusCodes.Status409Conflict)
                ],
            "GetAll" =>
            [
                TypedResponse(typeof(IEnumerable<>).MakeGenericType(responseDtoType), StatusCodes.Status200OK)
            ],
            "GetById" =>
            [
                TypedResponse(responseDtoType, StatusCodes.Status200OK),
                StatusResponse(StatusCodes.Status404NotFound)
            ],
            "Update" =>
            [
                TypedResponse(responseDtoType, StatusCodes.Status200OK),
                StatusResponse(StatusCodes.Status400BadRequest),
                StatusResponse(StatusCodes.Status404NotFound),
                StatusResponse(StatusCodes.Status409Conflict)
            ],
            "Delete" =>
            [
                StatusResponse(StatusCodes.Status204NoContent),
                StatusResponse(StatusCodes.Status404NotFound)
            ],
            _ => Array.Empty<ProducesResponseTypeAttribute>()
        };
    }

    private static ProducesResponseTypeAttribute TypedResponse(Type responseType, int statusCode) =>
        new(responseType, statusCode);

    private static ProducesResponseTypeAttribute StatusResponse(int statusCode) =>
        new(statusCode);
}
