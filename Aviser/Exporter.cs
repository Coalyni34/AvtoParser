using System.Text;

public class CsvExporter
{
    public void ExportGoodsToCsv(List<Good> goods, string filePath)
    {
        var csvContent = new StringBuilder();
        
        csvContent.AppendLine("\"Cost\";\"Name\";\"Description\";\"Link\"");
        
        foreach (var good in goods)
        {
            string cost = good.Cost?.ToString() ?? "";
            string name = EscapeForCsv(good.Name);
            string description = EscapeForCsv(good.Description);
            string link = EscapeForCsv(good.Link);
            
            csvContent.AppendLine($"\"{cost}\";\"{name}\";\"{description}\";\"{link}\"");
        }
        
        File.WriteAllText(filePath, csvContent.ToString(), Encoding.UTF8);
    }

    private string EscapeForCsv(string? value)
    {
        if (string.IsNullOrEmpty(value)) return "";
        
        return value.Replace("\"", "\"\"");
    }
}