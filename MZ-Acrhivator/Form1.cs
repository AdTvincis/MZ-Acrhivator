using System.Reflection;

namespace MZ_Acrhivator
{
    public partial class Form1 : Form
    {
        string PathFile;
        string ArchiveFile;
        string PassFile;
        public Form1()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.ShowDialog();
            PathFile = folderBrowserDialog1.SelectedPath;
            textBox1.Text = PathFile;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            saveFileDialog1.ShowDialog();
            ArchiveFile = saveFileDialog1.FileName + ".mz";
            saveFileDialog1.FileName = "";
            PassFile = textBox2.Text;
            textBox1.Text = "";
            textBox2.Text = "";
            MZArchive.PackFolder(PathFile, ArchiveFile, PassFile);
            PathFile = "";
            ArchiveFile = "";
            PassFile = "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            ArchiveFile = openFileDialog1.FileName;
            textBox4.Text = ArchiveFile;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.ShowDialog();
            PathFile = folderBrowserDialog1.SelectedPath;
            folderBrowserDialog1.SelectedPath = "";
            PassFile = textBox3.Text;
            textBox3.Text = "";
            textBox4.Text = "";
            MZArchive.Unpack(ArchiveFile, PathFile, PassFile);
            PathFile = "";
            ArchiveFile = "";
            PassFile = "";
        }
    }
}
