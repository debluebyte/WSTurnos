using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystem.Cross.Domain
{
    public interface IEntityBase<T>
    {
        int Id { get; set; }
        bool Active { get; set; }
    }
}
