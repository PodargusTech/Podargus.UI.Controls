using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Podargus.UI.WinForms.DataGridView.Models
{
    public class FormatRule
    {
        public required string ColumnName { get; set; }
        public required string Operator { get; set; }
        public required string Value { get; set; }
        public Color BackColor { get; set; }
        public Color ForeColor { get; set; }
    }
}
