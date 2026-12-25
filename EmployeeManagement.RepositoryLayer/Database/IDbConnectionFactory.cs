using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace EmployeeManagement.RepositoryLayer.Database
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }

}
