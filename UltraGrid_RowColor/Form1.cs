using Infragistics.Win.UltraWinGrid;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UltraGrid_RowColor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            ultraGrid1.DataSource = getTable();

            ultraGrid1.DisplayLayout.Override.HotTrackRowCellAppearance.BackColor = Color.Yellow;
        }

        private DataTable getTable()
        {
            DataTable table = new DataTable();

            table.Columns.Add("col1", typeof(Int32));
            table.Columns.Add("col2", typeof(string));
            table.Columns.Add("col3", typeof(string));

            for (int i = 0; i < 10; i++)
            {
                table.Rows.Add(new object[] { i, "test" + i, "ITEM" + i });
            }


            return table;
        }

        private void ultraGrid1_InitializeRow(object sender, InitializeRowEventArgs e)
        {
            if (e.Row.Index == 1 || e.Row.Index == 4)
            {
                e.Row.Appearance.BackColor = Color.Red;
            }
        }
    }
}
