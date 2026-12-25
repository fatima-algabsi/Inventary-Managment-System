using ivs.system.DbFiles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ivs.system
{
    public partial class Suppliers : Sample2
    {
        private bool isEditMode = false;
        private int SupplierID;
        private readonly retrieval re = new retrieval();
        public Suppliers()
        {
            InitializeComponent();
        }

        private void Suppliers_Load(object sender, EventArgs e)
        {
            Mainclass.disable(LeftPanel);
        }

        //  Buttons 

        public override void AddBtn_Click(object sender, EventArgs e)
        {
            Mainclass.enable_reset(LeftPanel);
            isEditMode = false;
        }

        public override void EditBtn_Click(object sender, EventArgs e)
        {
            Mainclass.enable(LeftPanel);
            isEditMode = true;
        }

        public override void SaveBtn_Click(object sender, EventArgs e)
        {
            if (HasInputErrors())
            {
                Mainclass.showMsg("All Filed is required", "Caption", "Error");
            }
            else
            {
                if (isEditMode) UpdateSupplier();
                else InsertSupplier();

                RefreshGrid();
            }

            Mainclass.disable_reset(LeftPanel);
        }

        public override void DelBtn_Click(object sender, EventArgs e)
        {
            if (Confirm("Are you sure Delect your record"))
            {
                Deletion delRecord = new Deletion();
                delRecord.deleting(SupplierID, "st_deleteSuppliers", "@id");
            }

            RefreshGrid();
            Mainclass.disable(LeftPanel);
        }

        public override void viewBtn_Click(object sender, EventArgs e)
        {
            RefreshGrid();
            Mainclass.disable_reset(LeftPanel);
        }

        public override void searchtxt_TextChanged(object sender, EventArgs e)
        {
            if (searchtxt.Text == "")
                RefreshGrid();
            else
                re.showSuppliers(Suppliers_dataGridView, IdGv, CompNameGv, EmployeeGv,
                    AddressGv, NTNGV, Phone1Gv, Phone2Gv, StsGv, searchtxt.Text);
        }

        //  Save helpers 

        private void InsertSupplier()
        {
            Insertion insertion = new Insertion();
            insertion.insertSuppliers(CompNameTxt.Text, EmpNameTxt.Text, AddressTxt.Text,
                Convert.ToInt32(PhnTxt.Text), GetStatus(), GetPhone2(), GetNtn());
        }

        private void UpdateSupplier()
        {
            if (!Confirm("Are you sure Update your record")) return;

            Updatation updatation = new Updatation();

            updatation.updateSuppliers(SupplierID, CompNameTxt.Text, EmpNameTxt.Text,
                AddressTxt.Text, Convert.ToInt32(PhnTxt.Text), GetStatus(),
                GetPhone2(), GetNtn());
        }

        private short GetStatus()
        {
            return (short)(StatusDD.SelectedIndex == 0 ? 1 : 0);
        }

        private int? GetPhone2()
        {
            return Phn2Txt.Text == "" ? (int?)null : Convert.ToInt32(Phn2Txt.Text);
        }

        private string GetNtn()
        {
            return NTNTxt.Text == "" ? null : NTNTxt.Text;
        }

        //  Grid 

        private void RefreshGrid()
        {
            re.showSuppliers(Suppliers_dataGridView, IdGv, CompNameGv, EmployeeGv,
                AddressGv, NTNGV, Phone1Gv, Phone2Gv, StsGv);
        }

        private void Suppliers_dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
                FillForm(Suppliers_dataGridView.Rows[e.RowIndex]);

            Mainclass.disable(LeftPanel);
        }

        private void FillForm(DataGridViewRow row)
        {
            SupplierID = Convert.ToInt32(CellText(row, "IdGv"));
            CompNameTxt.Text = CellText(row, "CompNameGv");
            EmpNameTxt.Text = CellText(row, "EmployeeGv");   // bug fix: was CompNameGv
            AddressTxt.Text = CellText(row, "AddressGv");
            NTNTxt.Text = CellText(row, "NTNGV");
            PhnTxt.Text = CellText(row, "Phone1Gv");
            Phn2Txt.Text = CellText(row, "Phone2Gv");
            StatusDD.SelectedItem = CellText(row, "StsGv");
        }
        private static string CellText(DataGridViewRow row, string column)
        {
            return row.Cells[column].Value.ToString();
        }

        private bool Confirm(string message)
        {
            return MessageBox.Show(message, "Question", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        //  Validation 

        private bool HasInputErrors()
        {
            // Single | on purpose: every check must run so every label updates.
            return ShowErrorIf(CompNameErrorLbl, CompNameTxt.Text == "")
                 | ShowErrorIf(EmpErrorLbl, EmpNameTxt.Text == "")
                 | ShowErrorIf(AddressErrorLbl, AddressTxt.Text == "")
                 | ShowErrorIf(PhnErrorLbl, PhnTxt.Text == "")
                 | ShowErrorIf(StatusErrorLbl, StatusDD.SelectedIndex == -1);
        }

        private static bool ShowErrorIf(Control errorLabel, bool hasError)
        {
            errorLabel.Visible = hasError;
            return hasError;
        }

        private void CompNameTxt_TextChanged(object sender, EventArgs e)
        {
            ShowErrorIf(CompNameErrorLbl, CompNameTxt.Text == "");
        }

        private void EmpNameTxt_TextChanged(object sender, EventArgs e)
        {
            ShowErrorIf(EmpErrorLbl, EmpNameTxt.Text == "");
        }

        private void AddressTxt_TextChanged(object sender, EventArgs e)
        {
            ShowErrorIf(AddressErrorLbl, AddressTxt.Text == "");
        }

        private void PhnTxt_TextChanged(object sender, EventArgs e)
        {
            ShowErrorIf(PhnErrorLbl, PhnTxt.Text == "");
        }

        private void StatusDD_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowErrorIf(StatusErrorLbl, StatusDD.SelectedIndex == -1);
        }
    }
}
