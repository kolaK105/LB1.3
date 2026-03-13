using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace lb3
{
    public class str
    {
        private string data;

        public str()
        {
            data = "";
        }

        public str(string s)
        {
            data = s;
        }

        public str(str other)
        {
            data = other.data;
        }

        ~str()
        {
        }

        public int GetLength()
        {
            return data.Length;
        }

        public string GetData()
        {
            return data;
        }

        public static str operator +(str a, str b)
        {
            return new str(a.data + b.data);
        }

        public static str operator *(str a, int multiplier)
        {
            string result = "";

            foreach (char c in a.data)
            {
                for (int i = 0; i < multiplier; i++)
                {
                    result += c;
                }
            }
            return new str(result);
        }
    }
}