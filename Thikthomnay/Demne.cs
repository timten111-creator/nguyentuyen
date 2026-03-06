using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Thikthomnay
{
    public class Demne
        {
            public bool dem(int number)
            {
                if (number < 1 || number > 100)
                {
                    throw new ArgumentOutOfRangeException("Số phải nằm trong khoảng từ 1 đến 100");
                }
                return number % 5 != 0;
            }
        }
}
