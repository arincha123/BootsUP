using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boots
{
    public partial class Product
    {
        public string CoverPath => PhotoPath == null ? "/images/picture.png" : $"/images/{PhotoPath}";
        public bool DiscountMore15 => Discount > 15;
        public bool DiscountIsExist => Discount > 0;
        public decimal ReducePrice => DiscountIsExist ? Price - ((Price * Discount) / 100) : Price;
        public bool ProdOutOfStock => QuantityStocke == 0;

    }
}
