using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Data.SqlClient;

namespace ivs.system
{
    class Mainclass
    {
        // Database connection (field order matters: path, then s, then con)
        private static string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        private static string s = File.ReadAllText(path + "\\connect");
        public static SqlConnection con = new SqlConnection(s);

        //  Messages and windows 

        public static DialogResult showMsg(string msg, string heading, string type)
        {
            return MessageBox.Show(msg, heading, MessageBoxButtons.OK, GetIcon(type));
        }

        private static MessageBoxIcon GetIcon(string type)
        {
            if (type == "success") return MessageBoxIcon.Information;
            if (type == "Error") return MessageBoxIcon.Error;
            return MessageBoxIcon.Question;
        }

        public static void showWindow(Form openWin, Form closeWin, Form MdIWin)
        {
            closeWin.Close();
            showWindow(openWin, MdIWin);
        }

        public static void showWindow(Form openWin, Form MdIWin)
        {
            openWin.MdiParent = MdIWin;
            openWin.WindowState = FormWindowState.Maximized;
            openWin.Show();
        }

        //  Panel state 

        public static void disable_reset(Panel p)
        {
            SetPanelState(p, enabled: false, reset: true);
        }

        public static void disable(Panel p)
        {
            SetPanelState(p, enabled: false, reset: false);
        }

        public static void enable_reset(Panel p)
        {
            SetPanelState(p, enabled: true, reset: true);
        }

        public static void enable(Panel p)
        {
            SetPanelState(p, enabled: true, reset: false);
        }

        private static void SetPanelState(Panel p, bool enabled, bool reset)
        {
            foreach (Control c in p.Controls)
            {
                if (c is TextBox t)
                    SetTextBoxState(t, enabled, reset);
                else if (c is ComboBox cb)
                    SetComboBoxState(cb, enabled, reset);
                else if (c is RadioButton rb)
                {
                    rb.Enabled = enabled;
                    if (reset) rb.Checked = false;
                }
                else if (c is CheckBox ch)
                {
                    ch.Enabled = enabled;
                    if (reset) ch.Checked = false;
                }
            }
        }

        private static void SetTextBoxState(TextBox t, bool enabled, bool reset)
        {
            if (reset) t.Text = "";
            t.Enabled = enabled;
            t.BackColor = GetBackColor(enabled);
        }

        private static void SetComboBoxState(ComboBox cb, bool enabled, bool reset)
        {
            if (reset) cb.Text = "";
            cb.Enabled = enabled;
            if (reset) cb.SelectedIndex = -1;
            cb.BackColor = GetBackColor(enabled);
        }

        private static System.Drawing.Color GetBackColor(bool enabled)
        {
            return enabled ? System.Drawing.Color.White : System.Drawing.Color.DarkGray;
        }
    }
}
