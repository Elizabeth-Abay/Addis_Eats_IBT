namespace AddisEats.Model;

using AddisEats.Entity;

public interface OrderItemModelInterface
{

    Task<OrderItemEntity?> GetByNameAsync(string name, CancellationToken ct = default);
    Task<List<OrderItemEntity>> GetAllAsync(CancellationToken ct = default);
    //Task<bool> UpdateAsync(OrderRecord order, CancellationToken ct = ctoken);
    //Task<bool> DeleteAsync(int id, CancellationToken ct = ctoken);
}