using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Podargus.UI.Controls.WinForms.DataGrid.Models
{
    public class FormatRule
    {
        public string ColumnName { get; set; }
        public string Operator { get; set; }
        public string Value { get; set; }
        public Color BackColor { get; set; }
        public Color ForeColor { get; set; }
    }
}
