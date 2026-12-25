using ivs.system.DbFiles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;

namespace ivs.system
{
    public partial class PurchuaseInvoice : Sample2
    {
        private const int DeleteColumnIndex = 6;

        private int? ProID;
        private string[] ProductDataArr = new string[4];
        private float lineTotal;
        private float grossTotal;
        private int Count;
        private readonly Regex prReg = new Regex(@"^[0-9]*(?:\.[0-9]*)?$");
        private readonly retrieval re = new retrieval();

        public PurchuaseInvoice()
        {
            InitializeComponent();
        }

        private void PurchuaseInvoice_Load(object sender, EventArgs e)
        {
            re.ShowDropDownList("st_getSuppliersDataList", CompanyDD, "Company", "ID");
            Mainclass.disable(LeftPanel);
        }

        //  Product fields 

        private void BarcodeTxt_TextChanged(object sender, EventArgs e)
        {
            ProductDataArr = re.showProductWRTBarchoe(BarcodeTxt.Text);

            if (BarcodeTxt.Text == "")
                ClearProductFields();
            else
                ShowProduct();
        }

        private void ShowProduct()
        {
            ProID = Convert.ToInt32(ProductDataArr[1]);
            ProductTxt.Text = ProductDataArr[2];
            PPrizeTxt.Text = ProductDataArr[3];

            bool isUnknownBarcode = ProductDataArr[0] == null;
            BarErrorLbl.Visible = isUnknownBarcode;

            if (isUnknownBarcode)
                QtyTxt.Text = "";
            else
                QtyTxt.Focus();
        }

        private void ClearProductFields()
        {
            ProID = null;
            ProductTxt.Text = "";
            PPrizeTxt.Text = "";
            QtyTxt.Text = "";
            TtaAmtLbl.Text = "";
            Array.Clear(ProductDataArr, 0, ProductDataArr.Length);
        }

        private void CompanyDD_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowErrorIf(CompanyErrorLbl, CompanyDD.SelectedIndex == -1);
        }

        private void QtyTxt_TextChanged(object sender, EventArgs e)
        {
            if (QtyTxt.Text == "")
            {
                QtyTxt.Text = "";
                TtaAmtLbl.Text = "0.00";
            }
            else if (prReg.Match(QtyTxt.Text).Success)
            {
                ShowLineTotal();
            }
            else
            {
                QtyTxt.SelectAll();
            }
        }

        private void ShowLineTotal()
        {
            float quantity = Convert.ToSingle(QtyTxt.Text);
            float price = Convert.ToSingle(PPrizeTxt.Text);
            lineTotal = quantity * price;
            TtaAmtLbl.Text = lineTotal.ToString("#########.###");
        }

        // -——— Cart -———

        public override void AddBtn_Click(object sender, EventArgs e)
        {
            Mainclass.enable_reset(LeftPanel);
        }

        private void AddCartBtn_Click(object sender, EventArgs e)
        {
            if (HasInputErrors())
            {
                Mainclass.showMsg("All Filed is required", "Caption", "Error");
                return;
            }

            PurInv_dataGridView.Rows.Add(ProID, CompanyDD.Text, ProductTxt.Text,
                PPrizeTxt.Text, QtyTxt.Text, TtaAmtLbl.Text);

            AddToGrossTotal(lineTotal);
            BarcodeTxt.Text = "";
            ClearProductFields();
        }

        private bool HasInputErrors()
        {
            // Single | on purpose: every check must run so every label updates.
            return ShowErrorIf(CompanyErrorLbl, CompanyDD.SelectedIndex == -1)
                 | ShowErrorIf(BarErrorLbl, BarcodeTxt.Text == "")
                 | ShowErrorIf(QtyErrorLbl, QtyTxt.Text == "");
        }

        private static bool ShowErrorIf(Control errorLabel, bool hasError)
        {
            errorLabel.Visible = hasError;
            return hasError;
        }

        private void PurInv_dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1 || e.ColumnIndex != DeleteColumnIndex) return;

            RemoveFromCart(PurInv_dataGridView.Rows[e.RowIndex]);
        }
        private void RemoveFromCart(DataGridViewRow row)
        {
            AddToGrossTotal(-Convert.ToSingle(CellText(row, "TotalAmtGv")));
            PurInv_dataGridView.Rows.Remove(row);
        }

        private void AddToGrossTotal(float amount)
        {
            grossTotal += amount;
            GrossAmtPrzTxt.Text = grossTotal.ToString();
        }

        // -——— Save -———

        public override void SaveBtn_Click(object sender, EventArgs e)
        {
            Insertion insertion = new Insertion();
            Updatation updatation = new Updatation();

            using (TransactionScope transaction = new TransactionScope())
            {
                Int64 invoiceId = insertion.insertPurchaseInvoice(DateTime.Now.Date,
                    retrieval._UId, Convert.ToInt32(CompanyDD.SelectedValue));

                foreach (DataGridViewRow row in PurInv_dataGridView.Rows)
                    SaveRow(insertion, updatation, invoiceId, row);

                ShowSaveResult();
                transaction.Complete();
            }
        }

        private void SaveRow(Insertion insertion, Updatation updatation,
            Int64 invoiceId, DataGridViewRow row)
        {
            int productId = Convert.ToInt32(CellText(row, "ProIdGv"));
            int quantity = Convert.ToInt32(CellText(row, "QtyGV"));
            float price = Convert.ToSingle(CellText(row, "PrizePUGv"));

            Count += insertion.insertPurchaseInvoiceDetails(invoiceId, productId,
                quantity, price);
            AddToStock(insertion, updatation, productId, quantity);
        }

        private void AddToStock(Insertion insertion, Updatation updatation,
            int productId, int quantity)
        {
            object stock = re.GetProductStockQuatity(productId);

            if (stock == null)
            {
                insertion.insertStock(productId, quantity);
                return;
            }

            int currentStock = Convert.ToInt32(stock);
            int newStock = currentStock + quantity;
            updatation.updateStock(productId, newStock);
        }

        private void ShowSaveResult()
        {
            if (Count > 0)
                Mainclass.showMsg("Purchuase Succcessfully ", "Success", "Success");
            else
                Mainclass.showMsg("Purchuase UnSucccessfully ", "Error", "Error");
        }

        public override void viewBtn_Click(object sender, EventArgs e)
        {
            purchuaseInvoiceDetails win = new purchuaseInvoiceDetails();
            Mainclass.showWindow(win, this, MDI.ActiveForm);
        }

        private static string CellText(DataGridViewRow row, string column)
        {
            return row.Cells[column].Value.ToString();
        }
    }
}