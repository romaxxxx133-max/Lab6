using System;
using System.Windows.Forms;

namespace lab6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            cmbSource.Items.Add("Vector");
            cmbSource.Items.Add("Bitmap");
            cmbSource.Items.Add("JPEG");
            cmbSource.Items.Add("PNG");

            cmbTarget.Items.Add("Vector");
            cmbTarget.Items.Add("Bitmap");
            cmbTarget.Items.Add("JPEG");
            cmbTarget.Items.Add("PNG");

            cmbSource.SelectedIndex = 0;
            cmbTarget.SelectedIndex = 1;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            string source = cmbSource.SelectedItem.ToString();
            string target = cmbTarget.SelectedItem.ToString();

            if (source == target)
            {
                rtbResult.Text = "Формати однакові. Конвертація не потрібна.";
                return;
            }

            if (source == "Vector" && target == "Bitmap")
            {
                VectorImage vector = new VectorImage();
                VectorToBitmapAdapter adapter = new VectorToBitmapAdapter(vector);
                rtbResult.Text = adapter.Convert();
            }
            else if (source == "Bitmap" && target == "JPEG")
            {
                BitmapImage bitmap = new BitmapImage();
                BitmapToJpegAdapter adapter = new BitmapToJpegAdapter(bitmap);
                rtbResult.Text = adapter.Convert();
            }
            else if (source == "JPEG" && target == "PNG")
            {
                JpegImage jpeg = new JpegImage();
                JpegToPngAdapter adapter = new JpegToPngAdapter(jpeg);
                rtbResult.Text = adapter.Convert();
            }
            else if (source == "PNG" && target == "Vector")
            {
                PngImage png = new PngImage();
                PngToVectorAdapter adapter = new PngToVectorAdapter(png);
                rtbResult.Text = adapter.Convert();
            }
            else
            {
                rtbResult.Text = "Для цього перетворення адаптер не реалізовано.";
            }
        }
    }
}