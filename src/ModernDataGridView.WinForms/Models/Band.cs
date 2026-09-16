using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRIT.UI.Controls.WinForms.DataGrid.Models
{
    public class Band
    {
        public string Name { get; set; }
        public List<string> Columns { get; set; } = new List<string>();
    }
}
