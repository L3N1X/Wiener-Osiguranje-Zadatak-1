using System.Data;

namespace WienerInsurance.Infrastructure.Database
{
    public interface IDbConnectionFactory
    {
        IDbConnection Create();
    }
}
