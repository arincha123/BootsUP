using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boots
{
    public partial class Order
    {
        public string NewArticle
        {
            get
            {
                string s = "";
                foreach (var item in Core.context.OrderProduct.Where(i => i.OrderId == Id).ToList())
                {
                    s += item.Product.Article + ", " + item.Quantity.ToString() + ", ";
                }
                if (!string.IsNullOrEmpty(s))
                {
                    s = s.Substring(0, s.Length - 2);
                }
                return s;
            }
        }
    }
}
