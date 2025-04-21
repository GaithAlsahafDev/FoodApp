using FoodApp.FoodMenu.Api.Contracts;
using FoodApp.OrderProcessing.Api.Contracts;
using FoodApp.OrderProcessing.Persistence.Contracts;
using FoodApp.OrderProcessing.Service.Models;

namespace FoodApp.OrderProcessing.Service;

public static class OrderMappingExtensions
{
    //==========================================================================================
    // من مودل الى ستورج
    public static OrderQuoteStorageContract ToStorageContract(this OrderQuoteModel model)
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
    public static OrderQuoteResponseContract ToResponseContract(this OrderQuoteModel model)
    {
        return new OrderQuoteResponseContract(
            QuoteId: model.Id,
            Dishes: model.Dishes.Select(d => new OrderedDishResponse(
                DishId: d.DishId,
                DishName: d.DishName,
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
    public static OrderedDishModel ToOrderedDishModel(this DishResponseContract dish, int quantity)
    {
        return new OrderedDishModel
        {
            DishId = dish.Id,
            DishName = dish.Name,
            Quantity = quantity,
            UnitPrice = dish.Price
        };
    }
    //==========================================================================================
}
