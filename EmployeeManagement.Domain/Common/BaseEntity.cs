using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.Domain.Common
{
    public class BaseEntity
    {
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
