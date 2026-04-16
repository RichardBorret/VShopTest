namespace VShop.IdentityServer.SeedDataBase
{
    public interface IDatabaseSeedInitializer
    {
        void InitializeRoles();
        void InitializeUsers();
    }
}
