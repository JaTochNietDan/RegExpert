using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RegExpert
{
    public partial class frmMain : Form
    {
        private Regex findExpression;
        private MatchCollection findMatches;

        public frmMain()
        {
            InitializeComponent();
        }

        private void ResetMatches()
        {
            treeMatches.Nodes.Clear();
            rtbTest.ResetHighlight();
        }

        private void txtRegex_TextChanged(object sender, EventArgs e)
        {
            if (txtRegex.Text == "")
            {
                ResetMatches();
                return;
            }

            try
            {
                findExpression = new Regex(txtRegex.Text);
            }
            catch(Exception)
            {
                txtRegex.BackColor = Color.Red;
                return;
            }

            txtRegex.BackColor = Color.White;

            FindOccurrences(findExpression);
        }

        private void FindOccurrences(Regex expr)
        {
            findMatches = expr.Matches(rtbTest.Text);

            ResetMatches();

            for (int match = 0; match < findMatches.Count; match++)
            {
                treeMatches.Nodes.Add(
                    "Match " + match + ": " + findMatches[match].Value + System.Environment.NewLine
                );

                rtbTest.HighlightText(findMatches[match].Index, findMatches[match].Length);

                for (int i = 1; i < findMatches[match].Groups.Count; i++)
                {
                    treeMatches.Nodes[match].Nodes.Add(
                        "\tGroup " + i + ": " + findMatches[match].Groups[i].Value + System.Environment.NewLine
                    );
                }
            }

            treeMatches.ExpandAll();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            Properties.Settings.Default.WindowWidth = Width;
            Properties.Settings.Default.WindowHeight = Height;
            Properties.Settings.Default.FindRegex = txtRegex.Text;
            Properties.Settings.Default.FindTest = rtbTest.Text;

            Properties.Settings.Default.Save();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            Width = Properties.Settings.Default.WindowWidth;
            Height = Properties.Settings.Default.WindowHeight;
            txtRegex.Text = Properties.Settings.Default.FindRegex;
            rtbTest.Text = Properties.Settings.Default.FindTest;

            txtRegex_TextChanged(sender, e);
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            new frmSettings().ShowDialog();

            txtRegex_TextChanged(sender, e);
        }

        private void treeMatches_AfterSelect(object sender, TreeViewEventArgs e)
        {
            TreeNode tn = treeMatches.SelectedNode;

            if(tn.Parent == null)
            {
                rtbTest.Select(
                    findMatches[tn.Index].Index,
                    findMatches[tn.Index].Length
                );
            }
            else
            {
                rtbTest.Select(
                    findMatches[tn.Parent.Index].Groups[tn.Index + 1].Index,
                    findMatches[tn.Parent.Index].Groups[tn.Index + 1].Length
                );
            }
        }

        private void frmMain_ResizeBegin(object sender, EventArgs e)
        {
            SuspendLayout();
        }

        private void frmMain_ResizeEnd(object sender, EventArgs e)
        {
            ResumeLayout();
        }

        private void rtbTest_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtRegex.Text == "")
                return;

            FindOccurrences(findExpression);
        }

        private void btnRegexReference_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("http://msdn.microsoft.com/en-us/library/az24scfc(v=vs.110).aspx");
        }
    }
}