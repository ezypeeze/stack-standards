namespace Shop.Application.Common;

public interface IRepository<TModel>
    where TModel : class, new()
{
    /// <summary>
    /// Stores a new model.
    /// </summary>
    Task<bool> CreateAsync(TModel model, CancellationToken cancellationToken = default);
}
