using System;
using FoodApp.FoodMenu.Api.Contracts;
using FoodApp.OrderProcessing.Api.Contracts;
using FoodApp.OrderProcessing.Persistence;
using FoodApp.OrderProcessing.Persistence.Contracts;
using FoodApp.OrderProcessing.Service.Models;

namespace FoodApp.OrderProcessing.Service;

public interface IOrderService
{
    Task<OrderQuoteResponseContract> CreateQuoteAsync(OrderQuoteRequestContract request);
}

public class OrderService(IOrderCosmosRepository repository, IMenuApiClient menuClient) : IOrderService
{
    public async Task<OrderQuoteResponseContract> CreateQuoteAsync(OrderQuoteRequestContract request)
    {
        try
        {
            List<OrderedDishModel>? dishModels = new List<OrderedDishModel>();

            foreach (OrderedDishRequest? item in request.Dishes)
            {
                DishResponseContract? dishData;

                try
                {
                    dishData = await menuClient.GetDishByIdAsync(item.DishId);
                }
                catch (Exception ex)
                {
                    throw new ApplicationException($"Error fetching dish with ID {item.DishId} from menu API.", ex);
                }

                if (dishData is null)
                    throw new ApplicationException($"Dish with ID {item.DishId} not found in menu API.");

                dishModels.Add(dishData.ToOrderedDishModel(item.Quantity));

            }

            var total = dishModels.Sum(d => d.UnitPrice * d.Quantity);

            var model = new OrderQuoteModel
            {
                Id = Guid.NewGuid().ToString(),
                Dishes = dishModels,
                TotalPrice = total,
                Type = request.Type,
                Note = request.Note,
            };

            try
            {
                OrderQuoteStorageContract? storage = model.ToStorageContract();
                await repository.CreateAsync(storage);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to save the quote in the database.", ex);
            }

            return model.ToResponseContract();
        }
        catch (Exception ex)
        {
            throw new ApplicationException($"CreateQuoteAsync failed during the quote creation process.{ex}");
        }

    }
}
