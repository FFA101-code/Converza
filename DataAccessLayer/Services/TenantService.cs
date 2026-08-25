using Microsoft.AspNetCore.Http;
using System.Linq;

namespace DataAccessLayer.Services
{
    public class TenantService : ITenantService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private int? _tenantIdOverride;

        public TenantService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int GetTenantId()
        {
            if (_tenantIdOverride.HasValue)
                return _tenantIdOverride.Value;

            var claim = _httpContextAccessor.HttpContext?.User?.Claims
                .FirstOrDefault(c => c.Type == "OrganizationId");

            if (claim != null && int.TryParse(claim.Value, out int tenantId))
                return tenantId;

            return 0;
        }

        public void SetTenantId(int tenantId)
        {
            _tenantIdOverride = tenantId;
        }
    }
}
