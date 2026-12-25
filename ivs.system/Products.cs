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
    public partial class Products : Sample2
    {
        private bool isEditMode = false;   // false = insert new, true = update
        private int ProID;
        private readonly retrieval re = new retrieval();

        public Products()
        {
            InitializeComponent();
        }

        private void Products_Load(object sender, EventArgs e)
        {
            Mainclass.disable(LeftPanel);
            re.ShowDropDownList("st_GetCatgoeryList", CatIdDD, "CatName", "Id");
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
                if (isEditMode) UpdateProduct();
                else InsertProduct();

                RefreshGrid();
            }

            Mainclass.disable_reset(LeftPanel);
        }

        public override void DelBtn_Click(object sender, EventArgs e)
        {
            if (Confirm("Are you sure Delect your record"))
            {
                Deletion delRecord = new Deletion();
                // BUG: this procedure deletes a CATEGORY. Replace with the product one.
                delRecord.deleting(ProID, "st_DeleteCat", "@id");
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
                re.showProducts(Product_dataGridView, IdGv, BarchorGv, NameGv, CatIDGV,
                    CatNameGv, PrizeGv, ExDateGv, StsGv, searchtxt.Text);
        }

        //  Save helpers 

        private void InsertProduct()
        {
            Insertion insertion = new Insertion();
            int categoryId = Convert.ToInt32(CatIdDD.SelectedValue);
            float price = Convert.ToSingle(PPrizeTxt.Text);

            if (HasExpiryDate())
                insertion.insertProduct(BrTxt.Text, PNameTxt.Text, categoryId, price,
                    GetStatus(), ExDatePickerTxt.Value);
            else
                insertion.insertProduct(BrTxt.Text, PNameTxt.Text, categoryId, price,
                    GetStatus());
        }

        private void UpdateProduct()
        {
            if (!Confirm("Are you sure Update your record")) return;

            Updatation updatation = new Updatation();
            int categoryId = Convert.ToInt32(CatIdDD.SelectedValue);
            float price = Convert.ToSingle(PPrizeTxt.Text);

            if (HasExpiryDate())
                updatation.updateProduct(ProID, BrTxt.Text, PNameTxt.Text, categoryId,
                    price, GetStatus(), ExDatePickerTxt.Value);
            else
                updatation.updateProduct(ProID, BrTxt.Text, PNameTxt.Text, categoryId,
                    price, GetStatus());
        }

        // Today's date in the picker means "no expiry date".
        private bool HasExpiryDate()
        {
            return ExDatePickerTxt.Value.Date != DateTime.Now.Date;
        }

        private short GetStatus()
        {
            return (short)(StatusDD.SelectedIndex == 0 ? 1 : 0);
        }

        //  Grid 

        private void RefreshGrid()
        {
            re.showProducts(Product_dataGridView, IdGv, BarchorGv, NameGv, CatIDGV,
                CatNameGv, PrizeGv, ExDateGv, StsGv);
        }

        private void Product_dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
                FillForm(Product_dataGridView.Rows[e.RowIndex]);

            Mainclass.disable(LeftPanel);
        }

        private void FillForm(DataGridViewRow row)
        {
            ProID = Convert.ToInt32(CellText(row, "IdGv"));
            PNameTxt.Text = CellText(row, "NameGv");
            BrTxt.Text = CellText(row, "BarchorGv");
            CatIdDD.SelectedItem = CellText(row, "CatIDGV");
            PPrizeTxt.Text = CellText(row, "PrizeGv");
            ExDatePickerTxt.Value = GetRowExpiryDate(row);
            StatusDD.SelectedItem = CellText(row, "StsGv");
        }

        private static DateTime GetRowExpiryDate(DataGridViewRow row)
        {
            if (row.Cells["ExDateGv"].FormattedValue.ToString() == "")
                return DateTime.Now;

            return Convert.ToDateTime(CellText(row, "ExDateGv"));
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
            return ShowErrorIf(BrErrorLbl, BrTxt.Text == "")
                 | ShowErrorIf(PNameErrorLbl, PNameTxt.Text == "")
                 | ShowErrorIf(CatIdDDErrorLbl, CatIdDD.Text == "")
                 | ShowErrorIf(PPrizeErrorLbl, PPrizeTxt.Text == "")
                 | HasExpiryDateError()
                 | ShowErrorIf(StatusErrorLbl, StatusDD.SelectedIndex == -1);
        }

        private bool HasExpiryDateError()
        {
            bool isPastDate = ExDatePickerTxt.Value.Date < DateTime.Now.Date;
            if (isPastDate) ExDatePickerErrorLbl.Text = "Invalid Date";

            return ShowErrorIf(ExDatePickerErrorLbl, isPastDate);
        }

        private static bool ShowErrorIf(Control errorLabel, bool hasError)
        {
            errorLabel.Visible = hasError;
            return hasError;
        }
    }
}
