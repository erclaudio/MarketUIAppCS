using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoginApp
{
    public partial class profiliFrm : Form
    {
        public profiliFrm()
        {
            InitializeComponent();
            Utyls.DataGridViewStyle(this.dataGridView1);
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void profiliFrm_Load(object sender, EventArgs e)
        {
            ReadData();
           
        }
        public void ReadData()
        {
            var result = DBoperations.GetListProfiles();
            dataGridView1.Rows.Clear();
            if (string.IsNullOrEmpty(result.Info))
            {
                if (result.ListProfiles.Count > 0)
                {
                    dataGridView1.Rows.Clear();
                    foreach (var row in result.ListProfiles)
                    {
                        dataGridView1.Rows.Add(row.ID, row.Type, row.Description);
                    }
                    dataGridView1.ClearSelection();
                }
            }
            else
            {
                MessageBox.Show(result.Info, "Loading Profiles", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new manageProfileFrm(this, 1,string.Empty,string.Empty,0).ShowDialog();
        }

        private void grbSearch_SizeChanged(object sender, EventArgs e)
        {
            grbSearch.Location = new Point((this.Width - grbSearch.Width) / 2, grbSearch.Location.Y);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // ignore header clicks

            int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);
            string type = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            string description = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();

            if (e.ColumnIndex == 3) // edit button column
            {
                new manageProfileFrm(this, 2, type, description, id).ShowDialog();
            }
            else if (e.ColumnIndex == 4) // delete button column
            {
                new manageProfileFrm(this, 3, type, description, id).ShowDialog();
                ReadData();
            }

        }
    }
}
