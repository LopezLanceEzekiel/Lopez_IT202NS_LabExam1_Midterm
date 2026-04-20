using LabExam1.Child_Forms;

namespace LabExam1
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void jeePOSIncToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild<POS_Inc>();
        }

        private void jeePOSOrderingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild<POS_Ordering>();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void simplePOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild<SimplePOS>();
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void jeePOSIncToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OpenChild<POS_Admin>();
        }

        private void jeePOSOrderingToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OpenChild<OrderingPOS_Admin>();
        }

        private void userAccountPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild<User_AccountFrm>();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            OpenChild<POS_Inc>();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            OpenChild<POS_Ordering>();
        }

        private void OpenChild<T>() where T : Form, new()
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is T)
                {
                    child.Activate();
                    return;
                }
            }

            T form = new T();
            form.MdiParent = this;
            form.Show();
        }
    }
}
