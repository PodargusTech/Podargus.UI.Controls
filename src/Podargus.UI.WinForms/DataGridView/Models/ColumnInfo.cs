using Podargus.UI.WinForms.DataGridView.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Podargus.UI.WinForms.DataGridView.Models
{
    public class ColumnInfo
    {
        public required string Name { get; set; }
        public float Width { get; set; }
        public bool Visible { get; set; } = true;
        public string Format { get; set; } = "{0}";
        public ColumnType ColType { get; set; } = ColumnType.Text;
        public int DisplayIndex { get; set; } = 0;
        public double MinValue { get; set; } = 0;
        public double MaxValue { get; set; } = 100;
    }
}
