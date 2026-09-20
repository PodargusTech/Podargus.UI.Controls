using Podargus.UI.Controls.WinForms.DataGrid.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Podargus.UI.Controls.WinForms.DataGrid.Models
{
    public class ColumnSummary
    {
        public string ColumnName { get; set; }
        public SummaryType SummaryType { get; set; }
    }
}
