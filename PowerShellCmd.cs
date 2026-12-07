using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chocolatey
{
    public static class PowerShellCmd
    {
        public static void PowerShellCommand(string cmd, ref TextBox txtMsg)
        {
            txtMsgClear(ref txtMsg);

            Form ownerForm = txtMsg != null ? txtMsg.FindForm() : Form.ActiveForm;
            lockForm(ownerForm, true);
            try
            {
                var sb = new StringBuilder();
                using (RunspaceInvoke invoker = new RunspaceInvoke())
                {
                    var someResult = invoker.Invoke(cmd);
                    someResult.ToList().ForEach(c => sb.AppendLine(c.ToString()));
                }
                txtMsg.Text = sb.ToString();
            }
            finally
            {
                lockForm(ownerForm, false);
            }
        }
        public static void txtMsgClear(ref TextBox txtMsg)
        {
            txtMsg.Text = "";
            Application.DoEvents();
        }
        public static void lockForm(bool lockIt)
        {
            lockForm(Form.ActiveForm, lockIt);
        }
        public static void lockForm(Form form, bool lockIt)
        {
            if (form != null)
            {
                SetButtonsEnabled(form, !lockIt);
            }
            Cursor.Current = lockIt ? Cursors.WaitCursor : Cursors.Default;
            Application.DoEvents();
        }
        private static void SetButtonsEnabled(Control container, bool enabled)
        {
            foreach (Control c in container.Controls)
            {
                if (c is Button)
                {
                    c.Enabled = enabled;
                }
                else if (c.HasChildren)
                {
                    SetButtonsEnabled(c, enabled);
                }
            }
        }
    }
}
