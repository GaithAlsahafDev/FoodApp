using FoodApp.OrderProcessing.Persistence.Contracts;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

public class InvoiceDocument : IDocument
{
    private readonly OrderQuoteStorageContract _quote;

    public InvoiceDocument(OrderQuoteStorageContract quote)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        _quote = quote;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A5);
            page.Margin(25);
            page.PageColor(Colors.White);
            page.DefaultTextStyle(x => x.FontSize(12).FontFamily("Arial"));

            page.Content().Column(column =>
            {
                column.Spacing(10);

                // Store name
                column.Item().AlignCenter().Text("FoodApp")
                    .Bold().FontSize(20);

                // Date & Order ID with full time
                column.Item().Text($"Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                column.Item().Text($"Order ID: {_quote.id}");

                column.Item().PaddingVertical(5).LineHorizontal(1);

                // Table
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn();   // Item
                        columns.ConstantColumn(40); // Qty
                        columns.ConstantColumn(60); // Price
                        columns.ConstantColumn(60); // Total
                    });

                    // Headers
                    table.Header(header =>
                    {
                        header.Cell().Text("Item").Bold();
                        header.Cell().Text("Qty").Bold();
                        header.Cell().Text("Price").Bold();
                        header.Cell().Text("Total").Bold();
                    });

                    // Rows
                    foreach (var dish in _quote.Dishes)
                    {
                        var total = dish.Quantity * dish.UnitPrice;

                        table.Cell().Text(dish.DishName ?? "-");
                        table.Cell().Text(dish.Quantity.ToString());
                        table.Cell().Text($"€{dish.UnitPrice:F2}");
                        table.Cell().Text($"€{total:F2}");
                    }
                });

                column.Item().LineHorizontal(1);

                // Final Total
                column.Item().AlignRight().Text($"Total: €{_quote.TotalPrice:F2}")
                    .Bold().FontSize(14);

                // Thank you message
                column.Item().PaddingTop(20).AlignCenter().Text("Enjoy your meal!")
                    .Italic().FontSize(13).FontColor(Colors.Grey.Darken2);
            });
        });
    }
}
