
using AddisEats.Api.Dtos;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public interface IRestaurantService
{
    PagedResponse<RestaurantDto> Search(RestaurantQuery query);

    RestaurantDto? GetById(int id);

    Restaurant? GetEntityById(int id);

    PagedResponse<MenuItemDto>? GetMenuByRestaurantId(
        int id,
        int page = 1,
        int limit = 10);
}
