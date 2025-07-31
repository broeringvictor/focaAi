namespace FocaAi.Domain.IdentityContext.Entities;

public class Role : FocaAi.Domain.SharedContext.Entities.Entity
{
    protected Role(){}
    
    public string Name { get; private set; } = string.Empty;
    public List<User> Users { get; set; } = new();
    

}