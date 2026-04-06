

using CsvHelper.Configuration;
using CsvHelper;
using System.Globalization;

public static class CsvHelperClass
{
    public static List<T> LireCsv<T>(string cheminCsv)
    {
        try
        {
            using (var reader = new StreamReader(cheminCsv))
            using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)))
            {
                return csv.GetRecords<T>().ToList();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de la lecture du fichier CSV : {ex.Message}");
            return new List<T>();
        }
    }
}
