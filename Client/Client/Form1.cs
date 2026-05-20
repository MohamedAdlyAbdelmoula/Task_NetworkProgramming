using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace Client
{
    public partial class Form1 : Form
    {
        TcpClient client;
        NetworkStream stream;
        string selectedFile = "";

        public Form1()
        {
            InitializeComponent();
        }
        private void richTextBox1_TextChanged(object sender,EventArgs e)
        {

        }

        private void txtFile_TextChanged( object sender,EventArgs e)
        {

        }

        private void btnBrowse_Click(object sender,EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedFile =ofd.FileName;
                txtFile.Text =selectedFile;
            }
        }
        private void ReadFull(NetworkStream stream, byte[] buffer,long size)
        {
            long total = 0;

            while (total < size)
            {
                int read =stream.Read(buffer,(int)total,(int)(size - total));

                if (read <= 0)
                {
                    throw new Exception("Connection Closed");
                }

                total += read;
            }
        }

        private void btnSend_Click(object sender,EventArgs e)
        {
            try
            {

                client = new TcpClient();
                client.Connect(textBox1.Text, int.Parse(textBox2.Text));
                stream = client.GetStream();
                richTextBox1.AppendText( "Connected To Server\n" );


                byte[] fileBytes =File.ReadAllBytes(selectedFile);
                string fileName = Path.GetFileName(selectedFile);
                byte[] nameBytes =Encoding.UTF8.GetBytes(fileName);
                byte[] nameSizeBytes =BitConverter.GetBytes(nameBytes.Length);

                stream.Write(nameSizeBytes,0,4);
                stream.Write(nameBytes,0,nameBytes.Length);

                byte[] fileSizeBytes =BitConverter.GetBytes((long)fileBytes.Length);

                stream.Write(fileSizeBytes,0,8);
                stream.Write(fileBytes,0,fileBytes.Length);

                richTextBox1.AppendText("File Sent Successfully\n");

                byte[] zipSizeBytes =new byte[8];
                ReadFull(stream,zipSizeBytes,8);
                long zipSize =BitConverter.ToInt64(zipSizeBytes,0);
                richTextBox1.AppendText("ZIP Size: "+ zipSize + " bytes\n");

                byte[] zipBytes = new byte[zipSize];

                ReadFull(stream,zipBytes,zipSize);

                string savePath =Path.Combine(Path.GetDirectoryName(selectedFile),
                                 Path.GetFileNameWithoutExtension(selectedFile) + ".zip");

                File.WriteAllBytes(savePath,zipBytes);
                richTextBox1.AppendText("Compressed File Received\n");
                richTextBox1.AppendText( savePath + "\n");

                stream.Close();
                client.Close();

                richTextBox1.AppendText("Connection Closed\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void IP_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}