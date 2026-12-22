using Podargus.UI.WinForms.DataGridView.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Podargus.UI.WinForms.DataGridView.Models
{
    public class ColumnSummary
    {
        public required string ColumnName { get; set; }
        public SummaryType SummaryType { get; set; }
    }
}
