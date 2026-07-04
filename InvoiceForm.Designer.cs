namespace Pizza
{
    partial class InvoiceForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblInvoiceTitle;
        private System.Windows.Forms.Label lblOrderNo;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Label lblSizeValue;
        private System.Windows.Forms.Label lblToppingsValue;
        private System.Windows.Forms.Label lblCrustValue;
        private System.Windows.Forms.Label lblWhereValue;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblSizePrice;
        private System.Windows.Forms.Label lblToppingsPrice;
        private System.Windows.Forms.Label lblCrustPrice;
        private System.Windows.Forms.Label lblPriceHeader;
        private System.Windows.Forms.Label separatorLine;
        private System.Windows.Forms.Label lblTotalLabel;
        private System.Windows.Forms.Label lblTotalValue;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblInvoiceTitle = new System.Windows.Forms.Label();
            this.lblOrderNo = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.panelBody = new System.Windows.Forms.Panel();
            this.lblCrustPrice = new System.Windows.Forms.Label();
            this.lblToppingsPrice = new System.Windows.Forms.Label();
            this.lblSizePrice = new System.Windows.Forms.Label();
            this.lblPriceHeader = new System.Windows.Forms.Label();
            this.lblWhereValue = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblCrustValue = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblToppingsValue = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblSizeValue = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.separatorLine = new System.Windows.Forms.Label();
            this.lblTotalLabel = new System.Windows.Forms.Label();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.SuspendLayout();

            // panelHeader
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(192, 0, 0);
            this.panelHeader.Controls.Add(this.lblInvoiceTitle);
            this.panelHeader.Controls.Add(this.lblOrderNo);
            this.panelHeader.Controls.Add(this.lblDate);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(520, 110);
            this.panelHeader.TabIndex = 0;

            // lblInvoiceTitle
            this.lblInvoiceTitle.AutoSize = true;
            this.lblInvoiceTitle.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblInvoiceTitle.ForeColor = System.Drawing.Color.White;
            this.lblInvoiceTitle.Location = new System.Drawing.Point(155, 15);
            this.lblInvoiceTitle.Name = "lblInvoiceTitle";
            this.lblInvoiceTitle.Size = new System.Drawing.Size(209, 47);
            this.lblInvoiceTitle.TabIndex = 0;
            this.lblInvoiceTitle.Text = "PIZZA ORDER";
            this.lblInvoiceTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblOrderNo
            this.lblOrderNo.AutoSize = true;
            this.lblOrderNo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblOrderNo.ForeColor = System.Drawing.Color.White;
            this.lblOrderNo.Location = new System.Drawing.Point(30, 65);
            this.lblOrderNo.Name = "lblOrderNo";
            this.lblOrderNo.Size = new System.Drawing.Size(100, 20);
            this.lblOrderNo.TabIndex = 1;

            // lblDate
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDate.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblDate.Location = new System.Drawing.Point(30, 85);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(120, 19);
            this.lblDate.TabIndex = 2;

            // panelBody
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.lblCrustPrice);
            this.panelBody.Controls.Add(this.lblToppingsPrice);
            this.panelBody.Controls.Add(this.lblSizePrice);
            this.panelBody.Controls.Add(this.lblPriceHeader);
            this.panelBody.Controls.Add(this.lblWhereValue);
            this.panelBody.Controls.Add(this.label7);
            this.panelBody.Controls.Add(this.lblCrustValue);
            this.panelBody.Controls.Add(this.label5);
            this.panelBody.Controls.Add(this.lblToppingsValue);
            this.panelBody.Controls.Add(this.label3);
            this.panelBody.Controls.Add(this.lblSizeValue);
            this.panelBody.Controls.Add(this.label1);
            this.panelBody.Controls.Add(this.separatorLine);
            this.panelBody.Controls.Add(this.lblTotalLabel);
            this.panelBody.Controls.Add(this.lblTotalValue);
            this.panelBody.Location = new System.Drawing.Point(0, 110);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(520, 260);
            this.panelBody.TabIndex = 1;

            // label1 - "Size:"
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(30, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "Size:";

            // lblSizeValue
            this.lblSizeValue.AutoSize = true;
            this.lblSizeValue.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblSizeValue.Location = new System.Drawing.Point(140, 20);
            this.lblSizeValue.Name = "lblSizeValue";
            this.lblSizeValue.Size = new System.Drawing.Size(60, 21);
            this.lblSizeValue.TabIndex = 1;

            // label3 - "Toppings:"
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(30, 55);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 21);
            this.label3.TabIndex = 2;
            this.label3.Text = "Toppings:";

            // lblToppingsValue
            this.lblToppingsValue.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblToppingsValue.Location = new System.Drawing.Point(140, 55);
            this.lblToppingsValue.Name = "lblToppingsValue";
            this.lblToppingsValue.Size = new System.Drawing.Size(200, 40);
            this.lblToppingsValue.TabIndex = 3;

            // label5 - "Crust:"
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(30, 100);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 21);
            this.label5.TabIndex = 4;
            this.label5.Text = "Crust:";

            // lblCrustValue
            this.lblCrustValue.AutoSize = true;
            this.lblCrustValue.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblCrustValue.Location = new System.Drawing.Point(140, 100);
            this.lblCrustValue.Name = "lblCrustValue";
            this.lblCrustValue.Size = new System.Drawing.Size(60, 21);
            this.lblCrustValue.TabIndex = 5;

            // label7 - "Where to Eat:"
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(30, 135);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(103, 21);
            this.label7.TabIndex = 6;
            this.label7.Text = "Where to Eat:";

            // lblWhereValue
            this.lblWhereValue.AutoSize = true;
            this.lblWhereValue.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblWhereValue.Location = new System.Drawing.Point(140, 135);
            this.lblWhereValue.Name = "lblWhereValue";
            this.lblWhereValue.Size = new System.Drawing.Size(60, 21);
            this.lblWhereValue.TabIndex = 7;

            // lblPriceHeader
            this.lblPriceHeader.AutoSize = true;
            this.lblPriceHeader.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPriceHeader.ForeColor = System.Drawing.Color.Gray;
            this.lblPriceHeader.Location = new System.Drawing.Point(400, 20);
            this.lblPriceHeader.Name = "lblPriceHeader";
            this.lblPriceHeader.Size = new System.Drawing.Size(42, 20);
            this.lblPriceHeader.TabIndex = 8;
            this.lblPriceHeader.Text = "Price";

            // lblSizePrice
            this.lblSizePrice.AutoSize = true;
            this.lblSizePrice.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblSizePrice.Location = new System.Drawing.Point(400, 50);
            this.lblSizePrice.Name = "lblSizePrice";
            this.lblSizePrice.Size = new System.Drawing.Size(40, 21);
            this.lblSizePrice.TabIndex = 9;

            // lblToppingsPrice
            this.lblToppingsPrice.AutoSize = true;
            this.lblToppingsPrice.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblToppingsPrice.Location = new System.Drawing.Point(400, 80);
            this.lblToppingsPrice.Name = "lblToppingsPrice";
            this.lblToppingsPrice.Size = new System.Drawing.Size(40, 21);
            this.lblToppingsPrice.TabIndex = 10;

            // lblCrustPrice
            this.lblCrustPrice.AutoSize = true;
            this.lblCrustPrice.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblCrustPrice.Location = new System.Drawing.Point(400, 110);
            this.lblCrustPrice.Name = "lblCrustPrice";
            this.lblCrustPrice.Size = new System.Drawing.Size(40, 21);
            this.lblCrustPrice.TabIndex = 11;

            // separatorLine
            this.separatorLine.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.separatorLine.Location = new System.Drawing.Point(30, 175);
            this.separatorLine.Name = "separatorLine";
            this.separatorLine.Size = new System.Drawing.Size(460, 2);
            this.separatorLine.TabIndex = 12;

            // lblTotalLabel
            this.lblTotalLabel.AutoSize = true;
            this.lblTotalLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotalLabel.Location = new System.Drawing.Point(30, 195);
            this.lblTotalLabel.Name = "lblTotalLabel";
            this.lblTotalLabel.Size = new System.Drawing.Size(78, 32);
            this.lblTotalLabel.TabIndex = 13;
            this.lblTotalLabel.Text = "TOTAL";

            // lblTotalValue
            this.lblTotalValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTotalValue.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
            this.lblTotalValue.Location = new System.Drawing.Point(330, 190);
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.Size = new System.Drawing.Size(160, 45);
            this.lblTotalValue.TabIndex = 14;
            this.lblTotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // btnPrint
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(192, 0, 0);
            this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(140, 390);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(140, 42);
            this.btnPrint.TabIndex = 2;
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);

            // btnClose
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(300, 390);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(140, 42);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // InvoiceForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(520, 450);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "InvoiceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Invoice - Pizza Order";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
