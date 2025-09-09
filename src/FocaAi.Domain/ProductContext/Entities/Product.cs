using FocaAi.Domain.SharedContext.Aggregates.Abstractions;
using FocaAi.Domain.SharedContext.Entities;
using FocaAi.Domain.SharedContext.ValueObjects;

namespace FocaAi.Domain.ProductContext.Entities;

public sealed class Product : Entity, IAggregateRoot
{
    #region Constructors

    private Product() : base(Guid.CreateVersion7(), Tracker.Create() ){}
    
    

    #endregion

    #region Properties

    public EntityDescription Description { get; private set; }
    public Slug Slug { get; private set; }
    

    #endregion
}