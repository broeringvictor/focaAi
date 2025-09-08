using FocaAi.Domain.SharedContext.Aggregates.Abstractions;

namespace FocaAi.Domain.SharedContext.Repository.Abstractions;


public interface IRepository<TEntity> where TEntity : IAggregateRoot;