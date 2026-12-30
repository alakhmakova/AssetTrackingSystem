using AssetTrackingSystem.Models;
using AssetTrackingSystem.Services;

namespace AssetTrackingSystem.UI;

// Prints assets as a table; column width = longest value or header + padding
// Rows are colored by end-of-life status: red = 3 months or less left, yellow = 6 months or less
public class AssetTablePrinter
{
    private readonly AssetService _service; // gives the local price for the "Local Price" column

    private const int ColumnPadding = 2; // extra spaces added to each column width

    // Indexes of the columns aligned to the right: "Price (USD)" (6) and "Local Price" (7)
    private static readonly int[] RightAlignedColumns = { 6, 7 };

    public AssetTablePrinter(AssetService service)
    {
        _service = service;
    }

    public void Print(List<Asset> assets)
    {
        string[] headers = { "Id", "Type", "Brand", "Model", "Office", "Purchase Date", "Price (USD)", "Local Price" };
        List<string[]> rows = assets.Select(ToRow).ToList();
        int[] widths = GetColumnWidths(headers, rows);
        int tableWidth = widths.Sum() + widths.Length - 1; // + one space between columns

        ConsoleMessages.ShowInfo(new string('-', tableWidth));
        ConsoleMessages.ShowInfo(FormatRow(headers, widths));
        ConsoleMessages.ShowInfo(new string('-', tableWidth));
        foreach (Asset asset in assets)
        {
            // 1. Pick the row color by the asset's status today
            switch (asset.GetStatus(DateTime.Today))
            {
                case LifeStatus.Red:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                case LifeStatus.Yellow:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                    // LifeStatus.Normal: keep the default color
            }

            // 2. Print the row in that color
            Console.WriteLine(FormatRow(ToRow(asset), widths));

            // 3. Back to the default color for the next row
            Console.ResetColor();
        }
        ConsoleMessages.ShowInfo(new string('-', tableWidth));
    }

    // One asset -> table cells as text
    private string[] ToRow(Asset asset)
    {
        return new[]
        {
            asset.Id.ToString(),
            asset.Type,
            asset.Brand,
            asset.Model,
            asset.Office.Name,
            asset.PurchaseDate.ToString(InputHelper.DateFormat),
            asset.PriceUsd.ToString("0.00"),
            FormatLocalPrice(asset),
        };
    }

    // The service calculates the price, the table only formats it; "N/A" when exchange rates are not available
    private string FormatLocalPrice(Asset asset)
    {
        decimal? localPrice = _service.GetLocalPrice(asset);
        if (localPrice == null)
        {
            return "N/A";
        }
        return $"{localPrice.Value:0.00} {asset.Office.Currency}";
    }

    // Widest value in each column (header included) + padding
    private static int[] GetColumnWidths(string[] headers, List<string[]> rows)
    {
        int[] widths = new int[headers.Length];
        for (int i = 0; i < headers.Length; i++)
        {
            int longest = headers[i].Length;
            foreach (string[] row in rows)
            {
                longest = Math.Max(longest, row[i].Length);
            }
            widths[i] = longest + ColumnPadding;
        }
        return widths;
    }

    // Pad each cell to its column width; price columns are aligned to the right, the rest to the left
    private static string FormatRow(string[] cells, int[] widths)
    {
        string[] padded = new string[cells.Length];
        for (int i = 0; i < cells.Length; i++)
        {
            bool alignRight = RightAlignedColumns.Contains(i);
            padded[i] = alignRight ? cells[i].PadLeft(widths[i]) : cells[i].PadRight(widths[i]);
        }
        return string.Join(" ", padded);
    }
}
