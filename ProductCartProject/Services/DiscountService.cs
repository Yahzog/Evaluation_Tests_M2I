using ProductCartProject.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductCartProject.Services
{
    public class DiscountService : IDiscountService
    {
        public decimal GetDiscountRate(string code)
        {
            if (code == "WELCOME10")
            {
                return 0.10m;
            }

            if (code == "VIP20")
            {
                return 0.20m;
            }

            return 0m;
        }
    }
}
