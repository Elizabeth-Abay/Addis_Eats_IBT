namespace AddisEats.Model;

using AddisEats.Entity;

public interface CartModelRepositoryInterface
{

	Task<string> CreateAsync(CartEntity order, CancellationToken ct=default);
	Task<CartEntity?> GetByIdAsync(string id, CancellationToken ct=default);
	Task<List<CartEntity>> GetAllAsync(CancellationToken ct=default);
	//Task<bool> UpdateAsync(OrderRecord order, CancellationToken ct = ctoken);
	//Task<bool> DeleteAsync(int id, CancellationToken ct = ctoken);
}

