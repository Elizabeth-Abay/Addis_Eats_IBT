namespace AddisEats.Data;

using AddisEats.Entity;


public class DeliveryFee
{
    public static List<Dictionary<string, decimal>> deliveryFees = new List<Dictionary<string, decimal>>{
         new () { {"addis ketema" , 120.00m} } ,
         new () { {"akaki kaliti" , 170.00m} } ,
         new () { {"arada" , 80.00m} } ,
         new () { {"bole" , 0.00m} } ,
         new () { {"gulele" , 60.00m} } ,
         new () { {"kirkos" , 0.00m} } ,
         new () { {"kolfe keranio" , 100.00m} } ,
         new () { {"lemi kura" , 200.00m} } ,
         new () { {"lideta" , 50.00m} } ,
         new () { {"nifas silk-lafto" , 30.00m} } ,
         new () { {"yeka" , 50.00m} }
    };

    public static decimal? GetFeeByPlace(string? placeName)
    {
        if (string.IsNullOrWhiteSpace(placeName))
            return null;

        string normalized = placeName.Trim();
        var dict = deliveryFees.FirstOrDefault(dict =>
            dict.Keys.Any(k => string.Equals(k, normalized, StringComparison.OrdinalIgnoreCase)));

        if (dict is null)
            return null;

        var matchingKey = dict.Keys.FirstOrDefault(k =>
            string.Equals(k, normalized, StringComparison.OrdinalIgnoreCase));

        return matchingKey is not null ? dict[matchingKey] : null;
    }
}