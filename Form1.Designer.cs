namespace Pizza
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();

            this.gbSize = new Guna.UI2.WinForms.Guna2Panel();
            this.lblSizeCaption = new System.Windows.Forms.Label();
            this.rbSamll = new Guna.UI2.WinForms.Guna2RadioButton();
            this.rbMedium = new Guna.UI2.WinForms.Guna2RadioButton();
            this.rbLarge = new Guna.UI2.WinForms.Guna2RadioButton();

            this.gbCrustType = new Guna.UI2.WinForms.Guna2Panel();
            this.lblCrustCaption = new System.Windows.Forms.Label();
            this.rbThinCrust = new Guna.UI2.WinForms.Guna2RadioButton();
            this.rbThickCrust = new Guna.UI2.WinForms.Guna2RadioButton();

            this.gbToppings = new Guna.UI2.WinForms.Guna2Panel();
            this.lblToppingsCaption = new System.Windows.Forms.Label();
            this.chkExtraChees = new Guna.UI2.WinForms.Guna2CheckBox();
            this.chkOnion = new Guna.UI2.WinForms.Guna2CheckBox();
            this.chkMushrooms = new Guna.UI2.WinForms.Guna2CheckBox();
            this.chkOlives = new Guna.UI2.WinForms.Guna2CheckBox();
            this.chkTomatos = new Guna.UI2.WinForms.Guna2CheckBox();
            this.chkGreenPeppers = new Guna.UI2.WinForms.Guna2CheckBox();

            this.gbWhereToEat = new Guna.UI2.WinForms.Guna2Panel();
            this.lblEatCaption = new System.Windows.Forms.Label();
            this.rbEatIn = new Guna.UI2.WinForms.Guna2RadioButton();
            this.rbTakeOut = new Guna.UI2.WinForms.Guna2RadioButton();

            this.panelSummary = new Guna.UI2.WinForms.Guna2Panel();
            this.lblSummaryCaption = new System.Windows.Forms.Label();
            this.lblSizeTag = new System.Windows.Forms.Label();
            this.lblSize = new System.Windows.Forms.Label();
            this.lblCrustTag = new System.Windows.Forms.Label();
            this.lblCrustType = new System.Windows.Forms.Label();
            this.lblEatTag = new System.Windows.Forms.Label();
            this.lblWhereToEat = new System.Windows.Forms.Label();
            this.lblToppingsTag = new System.Windows.Forms.Label();
            this.lblToppings = new System.Windows.Forms.Label();
            this.lblTotalTag = new System.Windows.Forms.Label();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.btnOrderPizza = new Guna.UI2.WinForms.Guna2Button();
            this.btnResetForm = new Guna.UI2.WinForms.Guna2Button();

            this.SuspendLayout();

            // ===================== panelHeader =====================
            this.panelHeader.BorderColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.panelHeader.BorderRadius = 12;
            this.panelHeader.BorderThickness = 1;
            this.panelHeader.FillColor = System.Drawing.Color.White;
            this.panelHeader.Location = new System.Drawing.Point(24, 24);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(900, 84);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.lblSubtitle);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.lblTitle.Location = new System.Drawing.Point(24, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Make your pizza";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblSubtitle.Location = new System.Drawing.Point(24, 48);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Pick a size, crust, and toppings, then review your order";

            // ===================== gbSize =====================
            this.gbSize.BorderColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.gbSize.BorderRadius = 12;
            this.gbSize.BorderThickness = 1;
            this.gbSize.FillColor = System.Drawing.Color.White;
            this.gbSize.Location = new System.Drawing.Point(24, 124);
            this.gbSize.Name = "gbSize";
            this.gbSize.Size = new System.Drawing.Size(560, 110);
            this.gbSize.Enter += new System.EventHandler(this.gbSize_Enter);
            this.gbSize.Controls.Add(this.lblSizeCaption);
            this.gbSize.Controls.Add(this.rbSamll);
            this.gbSize.Controls.Add(this.rbMedium);
            this.gbSize.Controls.Add(this.rbLarge);

            this.lblSizeCaption.AutoSize = true;
            this.lblSizeCaption.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSizeCaption.ForeColor = System.Drawing.Color.FromArgb(90, 90, 90);
            this.lblSizeCaption.Location = new System.Drawing.Point(20, 12);
            this.lblSizeCaption.Name = "lblSizeCaption";
            this.lblSizeCaption.Text = "Size";

            this.rbSamll.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbSamll.Location = new System.Drawing.Point(20, 50);
            this.rbSamll.Name = "rbSamll";
            this.rbSamll.Size = new System.Drawing.Size(90, 30);
            this.rbSamll.Tag = "18";
            this.rbSamll.Text = "Small";
            this.rbSamll.CheckedChanged += new System.EventHandler(this.rbSamll_CheckedChanged);

            this.rbMedium.Checked = true;
            this.rbMedium.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbMedium.Location = new System.Drawing.Point(200, 50);
            this.rbMedium.Name = "rbMedium";
            this.rbMedium.Size = new System.Drawing.Size(100, 30);
            this.rbMedium.Tag = "25";
            this.rbMedium.Text = "Medium";
            this.rbMedium.CheckedChanged += new System.EventHandler(this.rbMedium_CheckedChanged);

            this.rbLarge.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbLarge.Location = new System.Drawing.Point(390, 50);
            this.rbLarge.Name = "rbLarge";
            this.rbLarge.Size = new System.Drawing.Size(90, 30);
            this.rbLarge.Tag = "32";
            this.rbLarge.Text = "Large";
            this.rbLarge.CheckedChanged += new System.EventHandler(this.rbLarge_CheckedChanged);

            // ===================== gbCrustType =====================
            this.gbCrustType.BorderColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.gbCrustType.BorderRadius = 12;
            this.gbCrustType.BorderThickness = 1;
            this.gbCrustType.FillColor = System.Drawing.Color.White;
            this.gbCrustType.Location = new System.Drawing.Point(24, 246);
            this.gbCrustType.Name = "gbCrustType";
            this.gbCrustType.Size = new System.Drawing.Size(560, 100);
            this.gbCrustType.Controls.Add(this.lblCrustCaption);
            this.gbCrustType.Controls.Add(this.rbThinCrust);
            this.gbCrustType.Controls.Add(this.rbThickCrust);

            this.lblCrustCaption.AutoSize = true;
            this.lblCrustCaption.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCrustCaption.ForeColor = System.Drawing.Color.FromArgb(90, 90, 90);
            this.lblCrustCaption.Location = new System.Drawing.Point(20, 12);
            this.lblCrustCaption.Name = "lblCrustCaption";
            this.lblCrustCaption.Text = "Crust type";

            this.rbThinCrust.Checked = true;
            this.rbThinCrust.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbThinCrust.Location = new System.Drawing.Point(20, 50);
            this.rbThinCrust.Name = "rbThinCrust";
            this.rbThinCrust.Size = new System.Drawing.Size(120, 30);
            this.rbThinCrust.Tag = "0";
            this.rbThinCrust.Text = "Thin crust";
            this.rbThinCrust.CheckedChanged += new System.EventHandler(this.rbThinCrust_CheckedChanged);

            this.rbThickCrust.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbThickCrust.Location = new System.Drawing.Point(200, 50);
            this.rbThickCrust.Name = "rbThickCrust";
            this.rbThickCrust.Size = new System.Drawing.Size(130, 30);
            this.rbThickCrust.Tag = "1";
            this.rbThickCrust.Text = "Thick crust";
            this.rbThickCrust.CheckedChanged += new System.EventHandler(this.rbThickCrust_CheckedChanged);

            // ===================== gbToppings =====================
            this.gbToppings.BorderColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.gbToppings.BorderRadius = 12;
            this.gbToppings.BorderThickness = 1;
            this.gbToppings.FillColor = System.Drawing.Color.White;
            this.gbToppings.Location = new System.Drawing.Point(24, 358);
            this.gbToppings.Name = "gbToppings";
            this.gbToppings.Size = new System.Drawing.Size(560, 180);
            this.gbToppings.Controls.Add(this.lblToppingsCaption);
            this.gbToppings.Controls.Add(this.chkExtraChees);
            this.gbToppings.Controls.Add(this.chkOnion);
            this.gbToppings.Controls.Add(this.chkMushrooms);
            this.gbToppings.Controls.Add(this.chkOlives);
            this.gbToppings.Controls.Add(this.chkTomatos);
            this.gbToppings.Controls.Add(this.chkGreenPeppers);

            this.lblToppingsCaption.AutoSize = true;
            this.lblToppingsCaption.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblToppingsCaption.ForeColor = System.Drawing.Color.FromArgb(90, 90, 90);
            this.lblToppingsCaption.Location = new System.Drawing.Point(20, 12);
            this.lblToppingsCaption.Name = "lblToppingsCaption";
            this.lblToppingsCaption.Text = "Toppings";

            this.chkExtraChees.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkExtraChees.Location = new System.Drawing.Point(20, 48);
            this.chkExtraChees.Name = "chkExtraChees";
            this.chkExtraChees.Size = new System.Drawing.Size(160, 30);
            this.chkExtraChees.Tag = "1.5";
            this.chkExtraChees.Text = "Extra cheese";
            this.chkExtraChees.CheckedChanged += new System.EventHandler(this.chkExtraChees_CheckedChanged);

            this.chkOnion.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkOnion.Location = new System.Drawing.Point(300, 48);
            this.chkOnion.Name = "chkOnion";
            this.chkOnion.Size = new System.Drawing.Size(160, 30);
            this.chkOnion.Tag = "1";
            this.chkOnion.Text = "Onion";
            this.chkOnion.CheckedChanged += new System.EventHandler(this.chkOnion_CheckedChanged);

            this.chkMushrooms.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkMushrooms.Location = new System.Drawing.Point(20, 88);
            this.chkMushrooms.Name = "chkMushrooms";
            this.chkMushrooms.Size = new System.Drawing.Size(160, 30);
            this.chkMushrooms.Tag = "1.5";
            this.chkMushrooms.Text = "Mushrooms";
            this.chkMushrooms.CheckedChanged += new System.EventHandler(this.chkMushrooms_CheckedChanged);

            this.chkOlives.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkOlives.Location = new System.Drawing.Point(300, 88);
            this.chkOlives.Name = "chkOlives";
            this.chkOlives.Size = new System.Drawing.Size(160, 30);
            this.chkOlives.Tag = "1";
            this.chkOlives.Text = "Olives";
            this.chkOlives.CheckedChanged += new System.EventHandler(this.chkOlives_CheckedChanged);

            this.chkTomatos.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkTomatos.Location = new System.Drawing.Point(20, 128);
            this.chkTomatos.Name = "chkTomatos";
            this.chkTomatos.Size = new System.Drawing.Size(160, 30);
            this.chkTomatos.Tag = "1";
            this.chkTomatos.Text = "Tomatoes";
            this.chkTomatos.CheckedChanged += new System.EventHandler(this.chkTomatos_CheckedChanged);

            this.chkGreenPeppers.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkGreenPeppers.Location = new System.Drawing.Point(300, 128);
            this.chkGreenPeppers.Name = "chkGreenPeppers";
            this.chkGreenPeppers.Size = new System.Drawing.Size(180, 30);
            this.chkGreenPeppers.Tag = "1";
            this.chkGreenPeppers.Text = "Green peppers";
            this.chkGreenPeppers.CheckedChanged += new System.EventHandler(this.chckGreenPeppers_CheckedChanged);

            // ===================== gbWhereToEat =====================
            this.gbWhereToEat.BorderColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.gbWhereToEat.BorderRadius = 12;
            this.gbWhereToEat.BorderThickness = 1;
            this.gbWhereToEat.FillColor = System.Drawing.Color.White;
            this.gbWhereToEat.Location = new System.Drawing.Point(24, 552);
            this.gbWhereToEat.Name = "gbWhereToEat";
            this.gbWhereToEat.Size = new System.Drawing.Size(560, 100);
            this.gbWhereToEat.Controls.Add(this.lblEatCaption);
            this.gbWhereToEat.Controls.Add(this.rbEatIn);
            this.gbWhereToEat.Controls.Add(this.rbTakeOut);

            this.lblEatCaption.AutoSize = true;
            this.lblEatCaption.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEatCaption.ForeColor = System.Drawing.Color.FromArgb(90, 90, 90);
            this.lblEatCaption.Location = new System.Drawing.Point(20, 12);
            this.lblEatCaption.Name = "lblEatCaption";
            this.lblEatCaption.Text = "Where to eat";

            this.rbEatIn.Checked = true;
            this.rbEatIn.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbEatIn.Location = new System.Drawing.Point(20, 50);
            this.rbEatIn.Name = "rbEatIn";
            this.rbEatIn.Size = new System.Drawing.Size(100, 30);
            this.rbEatIn.Text = "Eat in";
            this.rbEatIn.CheckedChanged += new System.EventHandler(this.rbEatIn_CheckedChanged);

            this.rbTakeOut.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbTakeOut.Location = new System.Drawing.Point(200, 50);
            this.rbTakeOut.Name = "rbTakeOut";
            this.rbTakeOut.Size = new System.Drawing.Size(110, 30);
            this.rbTakeOut.Text = "Take out";
            this.rbTakeOut.CheckedChanged += new System.EventHandler(this.rbTakeOut_CheckedChanged);

            // ===================== panelSummary =====================
            this.panelSummary.BorderColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.panelSummary.BorderRadius = 12;
            this.panelSummary.BorderThickness = 1;
            this.panelSummary.FillColor = System.Drawing.Color.White;
            this.panelSummary.Location = new System.Drawing.Point(600, 124);
            this.panelSummary.Name = "panelSummary";
            this.panelSummary.Size = new System.Drawing.Size(324, 528);
            this.panelSummary.Controls.Add(this.lblSummaryCaption);
            this.panelSummary.Controls.Add(this.lblSizeTag);
            this.panelSummary.Controls.Add(this.lblSize);
            this.panelSummary.Controls.Add(this.lblCrustTag);
            this.panelSummary.Controls.Add(this.lblCrustType);
            this.panelSummary.Controls.Add(this.lblEatTag);
            this.panelSummary.Controls.Add(this.lblWhereToEat);
            this.panelSummary.Controls.Add(this.lblToppingsTag);
            this.panelSummary.Controls.Add(this.lblToppings);
            this.panelSummary.Controls.Add(this.lblTotalTag);
            this.panelSummary.Controls.Add(this.lblTotalPrice);
            this.panelSummary.Controls.Add(this.btnOrderPizza);
            this.panelSummary.Controls.Add(this.btnResetForm);

            this.lblSummaryCaption.AutoSize = true;
            this.lblSummaryCaption.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSummaryCaption.ForeColor = System.Drawing.Color.FromArgb(90, 90, 90);
            this.lblSummaryCaption.Location = new System.Drawing.Point(20, 18);
            this.lblSummaryCaption.Name = "lblSummaryCaption";
            this.lblSummaryCaption.Text = "Order summary";

            this.lblSizeTag.AutoSize = true;
            this.lblSizeTag.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSizeTag.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblSizeTag.Location = new System.Drawing.Point(20, 58);
            this.lblSizeTag.Name = "lblSizeTag";
            this.lblSizeTag.Text = "Size";

            this.lblSize.AutoSize = true;
            this.lblSize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSize.Location = new System.Drawing.Point(220, 58);
            this.lblSize.Name = "lblSize";
            this.lblSize.Text = "Medium";

            this.lblCrustTag.AutoSize = true;
            this.lblCrustTag.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCrustTag.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblCrustTag.Location = new System.Drawing.Point(20, 92);
            this.lblCrustTag.Name = "lblCrustTag";
            this.lblCrustTag.Text = "Crust type";

            this.lblCrustType.AutoSize = true;
            this.lblCrustType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCrustType.Location = new System.Drawing.Point(180, 92);
            this.lblCrustType.Name = "lblCrustType";
            this.lblCrustType.Text = "Thin crust";

            this.lblEatTag.AutoSize = true;
            this.lblEatTag.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEatTag.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblEatTag.Location = new System.Drawing.Point(20, 126);
            this.lblEatTag.Name = "lblEatTag";
            this.lblEatTag.Text = "Where to eat";

            this.lblWhereToEat.AutoSize = true;
            this.lblWhereToEat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblWhereToEat.Location = new System.Drawing.Point(220, 126);
            this.lblWhereToEat.Name = "lblWhereToEat";
            this.lblWhereToEat.Text = "Eat In.";

            this.lblToppingsTag.AutoSize = true;
            this.lblToppingsTag.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblToppingsTag.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblToppingsTag.Location = new System.Drawing.Point(20, 164);
            this.lblToppingsTag.Name = "lblToppingsTag";
            this.lblToppingsTag.Text = "Toppings";

            this.lblToppings.AutoSize = true;
            this.lblToppings.MaximumSize = new System.Drawing.Size(284, 0);
            this.lblToppings.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblToppings.Location = new System.Drawing.Point(20, 186);
            this.lblToppings.Name = "lblToppings";
            this.lblToppings.Text = "No Toppings";

            this.lblTotalTag.AutoSize = true;
            this.lblTotalTag.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTotalTag.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblTotalTag.Location = new System.Drawing.Point(20, 250);
            this.lblTotalTag.Name = "lblTotalTag";
            this.lblTotalTag.Text = "Total price";

            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTotalPrice.ForeColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.lblTotalPrice.Location = new System.Drawing.Point(20, 272);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Text = "$25";

            this.btnOrderPizza.BorderRadius = 8;
            this.btnOrderPizza.FillColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.btnOrderPizza.ForeColor = System.Drawing.Color.White;
            this.btnOrderPizza.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnOrderPizza.Location = new System.Drawing.Point(20, 340);
            this.btnOrderPizza.Name = "btnOrderPizza";
            this.btnOrderPizza.Size = new System.Drawing.Size(284, 46);
            this.btnOrderPizza.Text = "Order pizza";
            this.btnOrderPizza.Click += new System.EventHandler(this.btnOrderPizza_Click);

            this.btnResetForm.BorderRadius = 8;
            this.btnResetForm.BorderThickness = 1;
            this.btnResetForm.BorderColor = System.Drawing.Color.LightGray;
            this.btnResetForm.FillColor = System.Drawing.Color.White;
            this.btnResetForm.ForeColor = System.Drawing.Color.Black;
            this.btnResetForm.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnResetForm.Location = new System.Drawing.Point(20, 394);
            this.btnResetForm.Name = "btnResetForm";
            this.btnResetForm.Size = new System.Drawing.Size(284, 40);
            this.btnResetForm.Text = "Reset form";
            this.btnResetForm.Click += new System.EventHandler(this.btnResetForm_Click);

            // ===================== Form1 =====================
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.ClientSize = new System.Drawing.Size(948, 676);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.gbSize);
            this.Controls.Add(this.gbCrustType);
            this.Controls.Add(this.gbToppings);
            this.Controls.Add(this.gbWhereToEat);
            this.Controls.Add(this.panelSummary);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Name = "Form1";
            this.Text = "Pizza Order";
            this.ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private Guna.UI2.WinForms.Guna2Panel gbSize;
        private System.Windows.Forms.Label lblSizeCaption;
        private Guna.UI2.WinForms.Guna2RadioButton rbSamll;
        private Guna.UI2.WinForms.Guna2RadioButton rbMedium;
        private Guna.UI2.WinForms.Guna2RadioButton rbLarge;

        private Guna.UI2.WinForms.Guna2Panel gbCrustType;
        private System.Windows.Forms.Label lblCrustCaption;
        private Guna.UI2.WinForms.Guna2RadioButton rbThinCrust;
        private Guna.UI2.WinForms.Guna2RadioButton rbThickCrust;

        private Guna.UI2.WinForms.Guna2Panel gbToppings;
        private System.Windows.Forms.Label lblToppingsCaption;
        private Guna.UI2.WinForms.Guna2CheckBox chkExtraChees;
        private Guna.UI2.WinForms.Guna2CheckBox chkOnion;
        private Guna.UI2.WinForms.Guna2CheckBox chkMushrooms;
        private Guna.UI2.WinForms.Guna2CheckBox chkOlives;
        private Guna.UI2.WinForms.Guna2CheckBox chkTomatos;
        private Guna.UI2.WinForms.Guna2CheckBox chkGreenPeppers;

        private Guna.UI2.WinForms.Guna2Panel gbWhereToEat;
        private System.Windows.Forms.Label lblEatCaption;
        private Guna.UI2.WinForms.Guna2RadioButton rbEatIn;
        private Guna.UI2.WinForms.Guna2RadioButton rbTakeOut;

        private Guna.UI2.WinForms.Guna2Panel panelSummary;
        private System.Windows.Forms.Label lblSummaryCaption;
        private System.Windows.Forms.Label lblSizeTag;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.Label lblCrustTag;
        private System.Windows.Forms.Label lblCrustType;
        private System.Windows.Forms.Label lblEatTag;
        private System.Windows.Forms.Label lblWhereToEat;
        private System.Windows.Forms.Label lblToppingsTag;
        private System.Windows.Forms.Label lblToppings;
        private System.Windows.Forms.Label lblTotalTag;
        private System.Windows.Forms.Label lblTotalPrice;
        private Guna.UI2.WinForms.Guna2Button btnOrderPizza;
        private Guna.UI2.WinForms.Guna2Button btnResetForm;
    }
}