using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculatorProject
{
    public partial class frmCalculator: Form
    {
        public frmCalculator()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void OneBack()
        {
            if (tbCalcScreen.TextLength == 0) return;
            tbCalcScreen.Text = tbCalcScreen.Text.Substring(0, tbCalcScreen.TextLength - 1);
        }

        private void numberAndDot_Click(Button clickedButton)
        {
            var ButtonTag = clickedButton.Tag.ToString();

            if (ButtonTag == "Clear") tbCalcScreen.Clear();
            else if (ButtonTag == "OneBack") OneBack();
            else tbCalcScreen.Text += ButtonTag;

        }
        private void btnClicked(object sender, EventArgs e)
        {
            numberAndDot_Click((Button)sender);
        }

        private void tbTextBoxFontSize_Scroll(object sender, EventArgs e)
        {
            tbCalcScreen.Font = new Font(tbCalcScreen.Font.FontFamily, tbTextBoxFontSize.Value);
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            try
            {
                var result = new DataTable().Compute(tbCalcScreen.Text, null);

                tbCalcScreen.Text = result.ToString();
                errorProvider1.SetError(label2, "");

            }
            catch (Exception ex)
            {
                errorProvider1.SetError(label2, "Error: invalid expression");
            }
        }

        private void nightModeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            menuStrip1.BackColor = Color.PaleTurquoise;
            label2.ForeColor = Color.Black;
            this.BackColor = Color.Black;
            tbCalcScreen.BackColor = Color.Gray;
            label1.ForeColor = Color.White;
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button)
                {
                    if (ctrl.Tag == btnEqual.Tag) continue;
                    ctrl.BackColor = Color.Gray;
                }
            }

        }

        private void lightModeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            menuStrip1.BackColor = Color.MintCream;
            label2.ForeColor = Color.MintCream;
            this.BackColor = Color.MintCream;
            tbCalcScreen.BackColor = Color.White;
            label1.ForeColor = Color.Black;
            foreach (Control ctrl in this.Controls)
            {
                if(ctrl is Button)
                {
                    if (ctrl.Tag == btnEqual.Tag) continue;
                    ctrl.BackColor = Color.White;
                }
            }
        }

        private void changeFontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(fontDialog1.ShowDialog() == DialogResult.OK)
            {
                tbCalcScreen.Font = fontDialog1.Font;
            }
        }

        private void changeColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                tbCalcScreen.BackColor = colorDialog1.Color;
            }
        }

        private void frmCalculator_Load(object sender, EventArgs e)
        {

        }

        /*protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData >= Keys.D0 && keyData <= Keys.D9 || keyData == Keys.OemPeriod || keyData == Keys.Back)
            {
                tbCalcScreen.Text += keyData.ToString().Last();
                return true;
            }
            else if (keyData == Keys.Enter)
            {
                btnEqual.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }*/

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData >= Keys.D0 && keyData <= Keys.D9 || keyData == Keys.OemPeriod)
            {
                tbCalcScreen.Text += keyData.ToString().Last();
                return true;
            }
            else if (keyData == Keys.Back)
            {
                btnBack.PerformClick();
                return true;
            }
            else if (keyData == Keys.Enter)
            {
                btnEqual.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void frmCalculator_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsDigit(e.KeyChar)
                && e.KeyChar != '*'
                && e.KeyChar != '-'
                && e.KeyChar != '+'
                && e.KeyChar != '/'
                && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }
    }
}
