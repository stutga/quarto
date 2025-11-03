using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Quarto.App
{
    public class CellViewModel
    {
        public object Content { get; set; }

        public Tuple<int, int> Location { get; set; }

        public bool IsWinnerElement { get; set; }

        public override string ToString()
        {
            return (IsWinnerElement ? "Winner!!!" : "") +  Content?.ToString();
        }
    }
}
