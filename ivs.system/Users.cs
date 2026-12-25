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
    public partial class Users : Sample2
    {
        private bool isEditMode = false;   // false = insert new, true = update
        private int UserID;
        private readonly retrieval re = new retrieval();

        public Users()
        {
            InitializeComponent();
        }

        private void Users_Load(object sender, EventArgs e)
        {
            Mainclass.disable(LeftPanel);
        }

        // -——— Buttons -———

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
                Mainclass.showMsg("hello All Filed is required", "Caption", "Error");
            }
            else
            {
                if (isEditMode) UpdateUser();
                else InsertUser();

                RefreshGrid();
            }

            Mainclass.disable_reset(LeftPanel);
        }

        public override void DelBtn_Click(object sender, EventArgs e)
        {
            if (Confirm("Are you sure Delect your record"))
            {
                Deletion delRecord = new Deletion();
                delRecord.deleting(UserID, "st_deleteUser", "@id");
            }

            RefreshGrid();
            Mainclass.disable(LeftPanel);
        }

        public override void viewBtn_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        public override void searchtxt_TextChanged(object sender, EventArgs e)
        {
            re.showUser(UserdataGridView1, U_IdGv, U_NameGv, U_UsernameGv, U_EmailGv,
                U_PassGv, U_StsGv, searchtxt.Text);
        }

        //  Save helpers 

        private void InsertUser()
        {
            Insertion insertion = new Insertion();
            insertion.insertUser(U_NameTxt.Text, U_UsernameTxt.Text, U_EmailTxt.Text,
                U_PassTxt.Text, GetStatus());
        }

        private void UpdateUser()
        {
            if (!Confirm("Are you sure Update your record")) return;

            Updatation updatation = new Updatation();
            updatation.updateUser(UserID, U_NameTxt.Text, U_UsernameTxt.Text,
                U_EmailTxt.Text, U_PassTxt.Text, GetStatus());
        }

        private short GetStatus()
        {
            return (short)(U_StatusDD.SelectedIndex == 0 ? 1 : 0);
        }

        //  Grid 

        private void RefreshGrid()
        {
            re.showUser(UserdataGridView1, U_IdGv, U_NameGv, U_UsernameGv, U_EmailGv,
                U_PassGv, U_StsGv);
        }

        private void UserdataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
                FillForm(UserdataGridView1.Rows[e.RowIndex]);

            Mainclass.disable(LeftPanel);
        }

        private void FillForm(DataGridViewRow row)
        {
            UserID = Convert.ToInt32(CellText(row, "U_IdGv"));
            U_NameTxt.Text = CellText(row, "U_NameGv");
            U_UsernameTxt.Text = CellText(row, "U_UsernameGv");
            U_EmailTxt.Text = CellText(row, "U_EmailGv");
            U_PassTxt.Text = CellText(row, "U_PassGv");
            U_StatusDD.SelectedItem = CellText(row, "U_StsGv");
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
            return ShowErrorIf(U_UsernameErrorLbl, U_UsernameTxt.Text == "")
                 | ShowErrorIf(U_NameErrorLbl, U_NameTxt.Text == "")
                 | ShowErrorIf(U_EmailErrorLbl, U_EmailTxt.Text == "")
                 | ShowErrorIf(U_PassErrorLbl, U_PassTxt.Text == "")
                 | ShowErrorIf(U_StatusErrorLbl, U_StatusDD.SelectedIndex == -1);
        }

        private static bool ShowErrorIf(Control errorLabel, bool hasError)
        {
            errorLabel.Visible = hasError;
            return hasError;
        }
    }
}