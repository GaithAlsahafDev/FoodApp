using FoodApp.FoodMenu.Api.Contracts;
using FoodApp.OrderProcessing.Api.Contracts;
using FoodApp.OrderProcessing.Persistence.Contracts;
using FoodApp.OrderProcessing.Service.Models;

namespace FoodApp.OrderProcessing.Service;

public static class OrderMappingExtensions
{
    //==========================================================================================
    // من مودل الى ستورج
    public static OrderQuoteStorageContract FromModelToStorage(this OrderQuoteModel model)
    {
        return new OrderQuoteStorageContract(
        id: model.Id,
        Dishes: model.Dishes.Select(d => new OrderedDishStorageRecord(
            DishId: d.DishId,
            DishName: d.DishName,
            Quantity: d.Quantity,
            UnitPrice: d.UnitPrice
        )).ToList(),
        TotalPrice: model.TotalPrice,
        Type: model.Type.ToString(),
        Note: model.Note,
        InvoiceUrl: null,
        PaidAt: null
    );

    }
    //==========================================================================================
    // من مودل إلى ريسبونس
    public static OrderResponseContract FromModelToResponse(this OrderQuoteModel model)
    {
        return new OrderResponseContract(
            QuoteId: model.Id,
            Dishes: model.Dishes.Select(d => new OrderedDishResponse(
                DishId: d.DishId,
                DishName: d.DishName,
                DishFotoUrl: d.DishFotoUrl,
                Quantity: d.Quantity,
                UnitPrice: d.UnitPrice
            )).ToList(),
            TotalPrice: model.TotalPrice,
            Type: model.Type,
            Note: model.Note
        );
    }
    //==========================================================================================
    // من ريسبونس الى مودل
    public static OrderedDishModel FromDishResponseToModel(this DishResponseContract dish, int quantity)
    {
        return new OrderedDishModel
        {
            DishId = dish.Id,
            DishName = dish.Name,
            DishFotoUrl = dish.ImageUrl,
            Quantity = quantity,
            UnitPrice = dish.Price
        };
    }
    //==========================================================================================
}
