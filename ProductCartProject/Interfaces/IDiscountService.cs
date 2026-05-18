using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductCartProject.Interfaces
{
    public interface IDiscountService
    {
        decimal GetDiscountRate(string code);
    }
}
