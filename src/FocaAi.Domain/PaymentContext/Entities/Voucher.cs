using FocaAi.Domain.PaymentContext.ObjectValues;
using FocaAi.Domain.SharedContext.Entities;
using FocaAi.Domain.SharedContext.ValueObjects;

namespace FocaAi.Domain.PaymentContext.Entities;

public class Voucher : Entity
{
    #region Constructors
    
    private Voucher() : base(Guid.CreateVersion7(), SharedContext.ValueObjects.Tracker.Create())
    {
    }
    
    #endregion

    #region Properties
    
    public VoucherCode VoucherCode { get; private set; }
    public EntityDescription Description { get; private set; }
    public DiscountValidity DiscountValidity { get; private set; }
    
    

        

    #endregion
    
    
}