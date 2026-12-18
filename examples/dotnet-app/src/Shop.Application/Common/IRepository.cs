namespace Shop.Application.Common;

public interface IRepository<TModel>
    where TModel : class, new()
{
    /// <summary>
    /// Gets the model by its id, or null when there is none.
    /// </summary>
    Task<TModel?> GetAsync(string id, CancellationToken cancellationToken);

    /// <summary>
    /// Stores a new model.
    /// </summary>
    Task CreateAsync(TModel model, CancellationToken cancellationToken);
}
