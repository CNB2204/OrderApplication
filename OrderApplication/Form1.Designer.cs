namespace OrderApplication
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
            this.barcodeTextBox = new System.Windows.Forms.TextBox();
            this.scanLabel = new System.Windows.Forms.Label();
            this.labelUPC = new System.Windows.Forms.Label();
            this.labelSGTIN = new System.Windows.Forms.Label();
            this.labelBatch = new System.Windows.Forms.Label();
            this.itemsListBox = new System.Windows.Forms.ListBox();
            this.saveOrderButton = new System.Windows.Forms.Button();
            this.deleteItemButton = new System.Windows.Forms.Button();
            this.clearOrderButton = new System.Windows.Forms.Button();
            this.sendToAtmaButton = new System.Windows.Forms.Button();
            this.groupBoxScan = new System.Windows.Forms.GroupBox();
            this.groupBoxOrder = new System.Windows.Forms.GroupBox();
            this.cartonIdLabel = new System.Windows.Forms.Label();
            this.itemCountLabel = new System.Windows.Forms.Label();
            this.logoPictureBox = new System.Windows.Forms.PictureBox();
            this.scanTypeLabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();

            this.groupBoxScan.SuspendLayout();
            this.groupBoxOrder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).BeginInit();
            this.SuspendLayout();

            // barcodeTextBox
            this.barcodeTextBox.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.barcodeTextBox.Location = new System.Drawing.Point(20, 60);
            this.barcodeTextBox.Name = "barcodeTextBox";
            this.barcodeTextBox.Size = new System.Drawing.Size(340, 32);
            this.barcodeTextBox.TabIndex = 0;
            this.barcodeTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.barcodeTextBox_KeyPress);

            // scanLabel
            this.scanLabel.AutoSize = true;
            this.scanLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.scanLabel.Location = new System.Drawing.Point(20, 35);
            this.scanLabel.Name = "scanLabel";
            this.scanLabel.Size = new System.Drawing.Size(150, 20);
            this.scanLabel.TabIndex = 1;
            this.scanLabel.Text = "Scan UPC / RFID:";

            // scanTypeLabel
            this.scanTypeLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.scanTypeLabel.ForeColor = System.Drawing.Color.Gray;
            this.scanTypeLabel.Location = new System.Drawing.Point(20, 100);
            this.scanTypeLabel.Name = "scanTypeLabel";
            this.scanTypeLabel.Size = new System.Drawing.Size(340, 25);
            this.scanTypeLabel.TabIndex = 20;
            this.scanTypeLabel.Text = "Ready to scan...";

            // labelUPC
            this.labelUPC.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelUPC.Location = new System.Drawing.Point(20, 135);
            this.labelUPC.Name = "labelUPC";
            this.labelUPC.Size = new System.Drawing.Size(340, 25);
            this.labelUPC.TabIndex = 2;
            this.labelUPC.Text = "UPC: --";

            // labelSGTIN
            this.labelSGTIN.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelSGTIN.Location = new System.Drawing.Point(20, 165);
            this.labelSGTIN.Name = "labelSGTIN";
            this.labelSGTIN.Size = new System.Drawing.Size(340, 25);
            this.labelSGTIN.TabIndex = 3;
            this.labelSGTIN.Text = "SGTIN: --";

            // labelBatch
            this.labelBatch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelBatch.Location = new System.Drawing.Point(20, 195);
            this.labelBatch.Name = "labelBatch";
            this.labelBatch.Size = new System.Drawing.Size(340, 25);
            this.labelBatch.TabIndex = 4;
            this.labelBatch.Text = "Batch: --";

            // logoPictureBox
            this.logoPictureBox.Location = new System.Drawing.Point(20, 240);
            this.logoPictureBox.Name = "logoPictureBox";
            this.logoPictureBox.Size = new System.Drawing.Size(150, 150);
            this.logoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logoPictureBox.TabIndex = 21;
            this.logoPictureBox.TabStop = false;

            // itemsListBox
            this.itemsListBox.Font = new System.Drawing.Font("Consolas", 10F);
            this.itemsListBox.FormattingEnabled = true;
            this.itemsListBox.ItemHeight = 15;
            this.itemsListBox.Location = new System.Drawing.Point(20, 55);
            this.itemsListBox.Name = "itemsListBox";
            this.itemsListBox.Size = new System.Drawing.Size(550, 274);
            this.itemsListBox.TabIndex = 6;

            // itemCountLabel
            this.itemCountLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.itemCountLabel.ForeColor = System.Drawing.Color.DarkBlue;
            this.itemCountLabel.Location = new System.Drawing.Point(20, 30);
            this.itemCountLabel.Name = "itemCountLabel";
            this.itemCountLabel.Size = new System.Drawing.Size(250, 25);
            this.itemCountLabel.TabIndex = 22;
            this.itemCountLabel.Text = "Items: 0";

            // cartonIdLabel
            this.cartonIdLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.cartonIdLabel.ForeColor = System.Drawing.Color.Gray;
            this.cartonIdLabel.Location = new System.Drawing.Point(20, 340);
            this.cartonIdLabel.Name = "cartonIdLabel";
            this.cartonIdLabel.Size = new System.Drawing.Size(400, 25);
            this.cartonIdLabel.TabIndex = 11;
            this.cartonIdLabel.Text = "Order ID: (will generate on save)";

            // statusLabel
            this.statusLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.statusLabel.ForeColor = System.Drawing.Color.Gray;
            this.statusLabel.Location = new System.Drawing.Point(20, 365);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(550, 20);
            this.statusLabel.TabIndex = 30;
            this.statusLabel.Text = "";

            // deleteItemButton
            this.deleteItemButton.BackColor = System.Drawing.Color.MistyRose;
            this.deleteItemButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteItemButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.deleteItemButton.Location = new System.Drawing.Point(400, 390);
            this.deleteItemButton.Name = "deleteItemButton";
            this.deleteItemButton.Size = new System.Drawing.Size(170, 35);
            this.deleteItemButton.TabIndex = 10;
            this.deleteItemButton.Text = "Delete Selected";
            this.deleteItemButton.UseVisualStyleBackColor = false;
            this.deleteItemButton.Click += new System.EventHandler(this.deleteItemButton_Click);

            // clearOrderButton
            this.clearOrderButton.BackColor = System.Drawing.Color.LemonChiffon;
            this.clearOrderButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearOrderButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.clearOrderButton.Location = new System.Drawing.Point(220, 390);
            this.clearOrderButton.Name = "clearOrderButton";
            this.clearOrderButton.Size = new System.Drawing.Size(170, 35);
            this.clearOrderButton.TabIndex = 23;
            this.clearOrderButton.Text = "Clear All";
            this.clearOrderButton.UseVisualStyleBackColor = false;
            this.clearOrderButton.Click += new System.EventHandler(this.clearOrderButton_Click);

            // saveOrderButton
            this.saveOrderButton.BackColor = System.Drawing.Color.LightGreen;
            this.saveOrderButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveOrderButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.saveOrderButton.Location = new System.Drawing.Point(20, 390);
            this.saveOrderButton.Name = "saveOrderButton";
            this.saveOrderButton.Size = new System.Drawing.Size(180, 35);
            this.saveOrderButton.TabIndex = 7;
            this.saveOrderButton.Text = "Save Local";
            this.saveOrderButton.UseVisualStyleBackColor = false;
            this.saveOrderButton.Click += new System.EventHandler(this.saveOrderButton_Click);

            // sendToAtmaButton
            this.sendToAtmaButton.BackColor = System.Drawing.Color.LightSkyBlue;
            this.sendToAtmaButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sendToAtmaButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.sendToAtmaButton.Location = new System.Drawing.Point(20, 435);
            this.sendToAtmaButton.Name = "sendToAtmaButton";
            this.sendToAtmaButton.Size = new System.Drawing.Size(550, 45);
            this.sendToAtmaButton.TabIndex = 31;
            this.sendToAtmaButton.Text = "Send Order to atma.io";
            this.sendToAtmaButton.UseVisualStyleBackColor = false;
            this.sendToAtmaButton.Click += new System.EventHandler(this.sendToAtmaButton_Click);

            // groupBoxScan
            this.groupBoxScan.Controls.Add(this.scanLabel);
            this.groupBoxScan.Controls.Add(this.barcodeTextBox);
            this.groupBoxScan.Controls.Add(this.scanTypeLabel);
            this.groupBoxScan.Controls.Add(this.labelUPC);
            this.groupBoxScan.Controls.Add(this.labelSGTIN);
            this.groupBoxScan.Controls.Add(this.labelBatch);
            this.groupBoxScan.Controls.Add(this.logoPictureBox);
            this.groupBoxScan.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.groupBoxScan.Location = new System.Drawing.Point(20, 20);
            this.groupBoxScan.Name = "groupBoxScan";
            this.groupBoxScan.Size = new System.Drawing.Size(380, 420);
            this.groupBoxScan.TabIndex = 8;
            this.groupBoxScan.TabStop = false;
            this.groupBoxScan.Text = "Scan Item";

            // groupBoxOrder
            this.groupBoxOrder.Controls.Add(this.itemCountLabel);
            this.groupBoxOrder.Controls.Add(this.itemsListBox);
            this.groupBoxOrder.Controls.Add(this.cartonIdLabel);
            this.groupBoxOrder.Controls.Add(this.statusLabel);
            this.groupBoxOrder.Controls.Add(this.deleteItemButton);
            this.groupBoxOrder.Controls.Add(this.clearOrderButton);
            this.groupBoxOrder.Controls.Add(this.saveOrderButton);
            this.groupBoxOrder.Controls.Add(this.sendToAtmaButton);
            this.groupBoxOrder.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.groupBoxOrder.Location = new System.Drawing.Point(420, 20);
            this.groupBoxOrder.Name = "groupBoxOrder";
            this.groupBoxOrder.Size = new System.Drawing.Size(600, 500);
            this.groupBoxOrder.TabIndex = 9;
            this.groupBoxOrder.TabStop = false;
            this.groupBoxOrder.Text = "Order Items";

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1044, 541);
            this.Controls.Add(this.groupBoxOrder);
            this.Controls.Add(this.groupBoxScan);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Order Creation Tool - Barcode and RFID Scanner";
            this.groupBoxScan.ResumeLayout(false);
            this.groupBoxScan.PerformLayout();
            this.groupBoxOrder.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TextBox barcodeTextBox;
        private System.Windows.Forms.Label scanLabel;
        private System.Windows.Forms.Label labelUPC;
        private System.Windows.Forms.Label labelSGTIN;
        private System.Windows.Forms.Label labelBatch;
        private System.Windows.Forms.ListBox itemsListBox;
        private System.Windows.Forms.Button saveOrderButton;
        private System.Windows.Forms.Button deleteItemButton;
        private System.Windows.Forms.Button clearOrderButton;
        private System.Windows.Forms.Button sendToAtmaButton;
        private System.Windows.Forms.GroupBox groupBoxScan;
        private System.Windows.Forms.GroupBox groupBoxOrder;
        private System.Windows.Forms.Label cartonIdLabel;
        private System.Windows.Forms.Label itemCountLabel;
        private System.Windows.Forms.Label scanTypeLabel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.PictureBox logoPictureBox;
    }
}