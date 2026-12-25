using ivs.system.DbFiles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;

namespace ivs.system
{
    public partial class purchuaseInvoiceDetails : Sample2
    {
        private const int DeleteColumnIndex = 0;

        private readonly retrieval re = new retrieval();
        private readonly Insertion i = new Insertion();
        private readonly Updatation u = new Updatation();
        private readonly Deletion d = new Deletion();

        public purchuaseInvoiceDetails()
        {
            InitializeComponent();
        }

        //  Loading 

        private void purchuaseInvoiceDetails_Load(object sender, EventArgs e)
        {
            LoadInvoiceList();
        }

        private void DatePicker_ValueChanged(object sender, EventArgs e)
        {
            LoadInvoiceList();
        }

        private void LoadInvoiceList()
        {
            re.ShowDropDownListWTRTwoParam("st_getPurIvnList", CompanyDD, "Company", "ID",
                "@month", DatePicker.Value.Month, "@year", DatePicker.Value.Year);
        }

        private void CompanyDD_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CompanyDD.SelectedIndex == -1 || CompanyDD.SelectedIndex == 0) return;

            re.showPurInvDetailWRTPurID(Convert.ToInt64(CompanyDD.SelectedValue),
                PurInvDetail_dataGridView, PurInvDtlIdGv, ProIdGv, ProductGv,
                PrizePrUntGv, QtyGv, TotalAmtGv);

            GrossAmtPrzTxt.Text = CalculateGrossTotal().ToString();
        }

        private float CalculateGrossTotal()
        {
            float total = 0;

            foreach (DataGridViewRow row in PurInvDetail_dataGridView.Rows)
                total += Convert.ToSingle(CellText(row, "TotalAmtGv"));

            return total;
        }

        //  Deleting an item 

        private void PurInvDetail_dataGridView_CellClick_1(object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1 || e.ColumnIndex == -1) return;

            if (e.ColumnIndex != DeleteColumnIndex)
                Mainclass.showMsg(e.ColumnIndex.ToString(), "eror ", "Error");
            else if (ConfirmDelete())
                DeleteItem(PurInvDetail_dataGridView.Rows[e.RowIndex]);
        }

        private bool ConfirmDelete()
        {
            return MessageBox.Show("Are you sure?", "Caption", MessageBoxButtons.YesNo,
                MessageBoxIcon.Error) == DialogResult.Yes;
        }

        private void DeleteItem(DataGridViewRow row)
        {
            using (TransactionScope transaction = new TransactionScope())
            {
                int productId = Convert.ToInt32(CellText(row, "ProIdGv"));
                object stock = re.GetProductStockQuatity(productId);

                if (stock != null)
                {
                    RemoveFromStock(row, productId, Convert.ToInt32(stock));
                    RemoveFromInvoice(row);
                }

                transaction.Complete();
            }
        }

        private void RemoveFromStock(DataGridViewRow row, int productId, int currentStock)
        {
            int deletedQuantity = Convert.ToInt32(CellText(row, "QtyGV"));
            int newStock = currentStock - deletedQuantity;

            u.updateStock(productId, newStock);
            i.insertDelItemTranck(Convert.ToInt64(CompanyDD.SelectedValue), productId,
                newStock, DateTime.Today);
        }

        private void RemoveFromInvoice(DataGridViewRow row)
        {
            d.deleting(Convert.ToInt64(CellText(row, "PurInvDtlIdGv")),
                "st_deletePurInvDtlsWTRPvdId", "@id");

            float itemTotal = Convert.ToSingle(CellText(row, "TotalAmtGv"));
            float grossTotal = Convert.ToSingle(GrossAmtPrzTxt.Text) - itemTotal;
            GrossAmtPrzTxt.Text = grossTotal.ToString();

            PurInvDetail_dataGridView.Rows.Remove(row);
        }

        //  Navigation 

        public override void BackBtn_Click(object sender, EventArgs e)
        {
            PurchuaseInvoice hs = new PurchuaseInvoice();
            Mainclass.showWindow(hs, this, MDI.ActiveForm);
        }

        private static string CellText(DataGridViewRow row, string column)
        {
            return row.Cells[column].Value.ToString();
        }
    }
}
