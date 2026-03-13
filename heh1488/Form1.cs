using System.ComponentModel.DataAnnotations;
using heh1488.forms;
using heh1488.models;
using heh1488.service;
using heh1488.Service;
using Microsoft.EntityFrameworkCore.Sqlite;
using SQLitePCL;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace heh1488
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //Load();
            AddInfo();
        }
        /*
        private void Load()
        {
            using var db = new connect();
            db.Database.EnsureCreated();
        }
        */

        private void AddInfo()
        {
            dataGridView1.DataSource = getKakashkeee.GetPartners();
            dataGridView1.ReadOnly = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PartCardShow openTheDors = new PartCardShow();
            openTheDors.ShowDialog();
        }

        private void добавитьКакашкэToolStripMenuItem_Click(object sender, EventArgs e)
        {
            addPart kek = new addPart();
            kek.ShowDialog();
            kek.FormClosing += Kek_FormClosing;
        }

        private void Kek_FormClosing(object? sender, FormClosingEventArgs e)
        {
            dataGridView1.DataSource = getKakashkeee.GetPartners();
            dataGridView1.ReadOnly = true;
        }
        private void RowDelete(DataGridView dataGrid)
        {
            int rowIndx = dataGrid.SelectedCells[0].RowIndex;
            var row = dataGrid.Rows[rowIndx];
            var data = row.DataBoundItem;

            if (data is Partners partners)
            {
                DeleteKakashke.DeletePartnter(partners.Id);
                dataGridView1.DataSource = getKakashkeee.GetPartners();
                dataGridView1.ReadOnly = true;
            }
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Delete:
                    RowDelete(sender as DataGridView);
                    break;
            }
        }
    }
}
