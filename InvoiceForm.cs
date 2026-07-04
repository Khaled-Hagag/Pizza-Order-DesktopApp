using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Pizza
{
    public partial class InvoiceForm : Form
    {
        private string _size, _toppings, _crust, _whereToEat;
        private float _totalPrice;
        private PrintDocument _printDocument;

        public InvoiceForm(string size, string toppings, string crust, string whereToEat, float totalPrice)
        {
            _size = size;
            _toppings = toppings;
            _crust = crust;
            _whereToEat = whereToEat;
            _totalPrice = totalPrice;
            InitializeComponent();
            SetupPrinting();
            PopulateInvoice();
        }

        private void SetupPrinting()
        {
            _printDocument = new PrintDocument();
            _printDocument.PrintPage += PrintDocument_PrintPage;
        }

        private void PopulateInvoice()
        {
            lblOrderNo.Text = "#PZ-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
            lblDate.Text = DateTime.Now.ToString("dddd, MMM dd yyyy  hh:mm tt");
            lblSizeValue.Text = _size;
            lblToppingsValue.Text = _toppings;
            lblCrustValue.Text = _crust;
            lblWhereValue.Text = _whereToEat;
            lblTotalValue.Text = "$" + _totalPrice.ToString("F2");

            float toppingsPrice = 0;
            float sizePrice = 0;
            float crustPrice = 0;

            string[] toppingItems = _toppings.Split(new[] { ", " }, StringSplitOptions.None);
            int toppingCount = 0;
            foreach (var t in toppingItems)
                if (t != "No Toppings") toppingCount++;
            toppingsPrice = toppingCount * 5;

            if (_size == "Small") sizePrice = 20;
            else if (_size == "Medium") sizePrice = 30;
            else sizePrice = 40;

            if (_crust == "Thick Crust") crustPrice = 10;

            lblSizePrice.Text = "$" + sizePrice.ToString("F2");
            lblToppingsPrice.Text = "$" + toppingsPrice.ToString("F2");
            lblCrustPrice.Text = "$" + crustPrice.ToString("F2");
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            float y = 20;
            Font titleFont = new Font("Segoe UI", 20, FontStyle.Bold);
            Font headerFont = new Font("Segoe UI", 14, FontStyle.Bold);
            Font normalFont = new Font("Segoe UI", 12);
            Font smallFont = new Font("Segoe UI", 10);

            e.Graphics.DrawString("PIZZA INVOICE", titleFont, Brushes.DarkRed, 150, y);
            y += 50;

            e.Graphics.DrawString("Order: #PZ-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"), smallFont, Brushes.Gray, 20, y);
            y += 20;
            e.Graphics.DrawString(DateTime.Now.ToString("dddd, MMM dd yyyy  hh:mm tt"), smallFont, Brushes.Gray, 20, y);
            y += 40;

            e.Graphics.DrawLine(Pens.DarkGray, 20, y, 400, y);
            y += 10;

            e.Graphics.DrawString("ITEM", headerFont, Brushes.Black, 20, y);
            e.Graphics.DrawString("PRICE", headerFont, Brushes.Black, 320, y);
            y += 30;

            e.Graphics.DrawString("Size (" + _size + ")", normalFont, Brushes.Black, 20, y);
            e.Graphics.DrawString("$" + _totalPrice.ToString("F2"), normalFont, Brushes.Black, 320, y);
            y += 25;

            e.Graphics.DrawString("Toppings (" + _toppings + ")", normalFont, Brushes.Black, 20, y);
            y += 25;

            e.Graphics.DrawString("Crust (" + _crust + ")", normalFont, Brushes.Black, 20, y);
            y += 35;

            e.Graphics.DrawLine(Pens.DarkGray, 20, y, 400, y);
            y += 10;

            e.Graphics.DrawString("TOTAL", new Font("Segoe UI", 16, FontStyle.Bold), Brushes.DarkRed, 20, y);
            e.Graphics.DrawString("$" + _totalPrice.ToString("F2"), new Font("Segoe UI", 16, FontStyle.Bold), Brushes.DarkRed, 320, y);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintPreviewDialog preview = new PrintPreviewDialog
            {
                Document = _printDocument,
                Width = 800,
                Height = 600
            };
            preview.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
