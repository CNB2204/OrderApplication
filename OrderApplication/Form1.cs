using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OrderApplication
{
    public partial class Form1 : Form
    {
        private readonly BindingSource cartBinding = new BindingSource();
        private readonly List<CartItem> cartItems = new List<CartItem>();

        public Form1()
        {
            InitializeComponent();
            cartBinding.DataSource = cartItems;
            itemsListBox.DataSource = cartBinding;
            itemsListBox.DisplayMember = nameof(CartItem.ToString);
        }

        private void barcodeTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                string scan = barcodeTextBox.Text.Trim();
                barcodeTextBox.Clear();
                e.Handled = true;

                if (string.IsNullOrWhiteSpace(scan))
                    return;

                HandleScan(scan);
            }
        }

        private void HandleScan(string scan)
        {
            string gtin = null;

            // UPC-A (12) or GTIN-14 (14)
            if (scan.Length == 12 || scan.Length == 14)
            {
                // UPC-A → Convert to GTIN-14 by padding & adding check digit
                string padded = scan.PadLeft(13, '0');
                int checkDigit = CalculateCheckDigit(padded);
                gtin = padded + checkDigit;

                scanTypeLabel.Text = "UPC/GTIN scanned ✔";
                labelUPC.Text = $"UPC (GTIN-14): {gtin}";
                labelSGTIN.Text = "SGTIN: --";
                labelBatch.Text = "Batch: --";
            }
            else
            {
                // Unsupported → treat as batch / unknown
                scanTypeLabel.Text = "Unknown scan ✖";
                labelUPC.Text = "UPC: --";
                labelSGTIN.Text = "SGTIN: --";
                labelBatch.Text = $"Batch: {scan}";
                return;
            }

            AddToCart(gtin);
        }


        private void AddToCart(string gtin)
        {
            var existing = cartItems.FirstOrDefault(i => i.GTIN == gtin);

            if (existing != null)
                existing.Increment();
            else
                cartItems.Add(new CartItem(gtin));

            cartBinding.ResetBindings(false);
            UpdateItemCount();
        }

        private void UpdateItemCount()
        {
            int total = cartItems.Sum(i => i.Quantity);
            itemCountLabel.Text = $"Items: {total}";
        }

        private void deleteItemButton_Click(object sender, EventArgs e)
        {
            if (itemsListBox.SelectedItem is CartItem selected)
            {
                if (selected.Quantity > 1)
                {
                    selected.Quantity--;
                }
                else
                {
                    cartItems.Remove(selected);
                }

                cartBinding.ResetBindings(false);
                UpdateItemCount();
            }
        }

        private void clearOrderButton_Click(object sender, EventArgs e)
        {
            cartItems.Clear();
            cartBinding.ResetBindings(false);
            UpdateItemCount();
        }

        private void saveOrderButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Order saved locally!", "Saved");
        }

        private async void sendToAtmaButton_Click(object sender, EventArgs e)
        {
            try
            {
                statusLabel.ForeColor = Color.Black;
                statusLabel.Text = "Sending to atma.io…";

                var client = new AtmaIoClient();

                var items = cartItems
                    .Select(i => (i.GTIN, i.Quantity))
                    .ToList();

                await client.CreatePurchaseOrderAsync(items);

                statusLabel.ForeColor = Color.Green;
                statusLabel.Text = "Successfully sent to atma.io ✔";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "ATMA.io Error");
                statusLabel.ForeColor = Color.Red;
                statusLabel.Text = "Failed to send to atma.io ✖";
            }
        }

        private int CalculateCheckDigit(string gtin13)
        {
            int sum = 0;
            for (int i = 0; i < gtin13.Length; i++)
            {
                int digit = gtin13[i] - '0';
                sum += (i % 2 == 0) ? digit * 1 : digit * 3;
            }
            return (10 - (sum % 10)) % 10;
        }
    }
}
