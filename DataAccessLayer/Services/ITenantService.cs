namespace DataAccessLayer.Services
{
    public interface ITenantService
    {
        int GetTenantId();
        void SetTenantId(int tenantId);
    }
}
