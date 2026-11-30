namespace AddisEats.Model;


public interface DeliveryModelInterface
{

    Task<Dictionary<string , decimal>?> GetByNameAsync(string name, CancellationToken ct = default);
    Task<List<Dictionary<string, decimal>>> GetAllAsync(CancellationToken ct = default);
    //Task<bool> UpdateAsync(OrderRecord order, CancellationToken ct = ctoken);
    //Task<bool> DeleteAsync(int id, CancellationToken ct = ctoken);
}