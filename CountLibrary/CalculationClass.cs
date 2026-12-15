using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountLibrary
{
    public class CalculationClass
    {
        public static int VolumeCalculation(int CategoryId, int SupplierId, int Count, float Price, float Discount)
        {
            if (CategoryId > 3 || SupplierId > 2 || Price < 0 || Count < 0 || Discount < 0)
                return -1;

            double kCategory;
            switch (CategoryId)
            {
                case 1:
                    kCategory = 1.15;
                    break;
                case 2:
                    kCategory = 1.4;
                    break;
                default:
                    kCategory = 2.05;
                    break;
            }

            double percent;
            switch (SupplierId)
            {
                case 1:
                    percent = 0.3;
                    break;
                default:
                    percent = 0.12;
                    break;
            }

            return (int)(Count * (Price * (1 - Discount / 100)) * kCategory / (1 - percent / 100));
        }
    }
}
