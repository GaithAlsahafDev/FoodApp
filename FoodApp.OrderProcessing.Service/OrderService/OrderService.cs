using System;
using FoodApp.FoodMenu.Api.Contracts;
using FoodApp.OrderProcessing.Api.Contracts;
using FoodApp.OrderProcessing.Persistence;
using FoodApp.OrderProcessing.Persistence.Contracts;
using FoodApp.OrderProcessing.Service.Models;

namespace FoodApp.OrderProcessing.Service;

public interface IOrderService
{
    Task<OrderResponseContract> CreateOrderAsync(OrderRequestContract request);
}

public class OrderService(IOrderCosmosRepository repository, IMenuApiClient menuClient) : IOrderService
{
    public async Task<OrderResponseContract> CreateOrderAsync(OrderRequestContract request)
    {
        try
        {
            List<OrderedDishModel> dishModels = new List<OrderedDishModel>();

            foreach (var dish in request.Dishes)
            {
                DishResponseContract? dishData = await menuClient.GetDishByIdAsync(dish.DishId)
                               ?? throw new ApplicationException($"Dish with ID {dish.DishId} not found in menu API.");

                dishModels.Add(dishData.FromDishResponseToModel(dish.Quantity));
            }

            var model = new OrderQuoteModel
            {
                Id = Guid.NewGuid().ToString(),
                Dishes = dishModels,
                TotalPrice = dishModels.Sum(d => d.UnitPrice * d.Quantity),
                Type = request.Type,
                Note = request.Note
            };
            // create Cosoms document
            await repository.CreateAsync(model.FromModelToStorage());

            return model.FromModelToResponse();
        }
        catch (Exception ex)
        {
            throw new ApplicationException("CreateQuoteAsync failed during the quote creation process.", ex);
        }
    }
}
