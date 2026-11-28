using L_HApparel.Classes;
using System;
using System.Data;
using System.Windows.Forms;

namespace L_HApparel.Forms
{
    /// <summary>
    /// Enforces the Max Product Limit (set in Settings) on the Inventory screen.
    /// Stock IN and Return - Inventory In are refused when they would push a product's total stock above the limit.
    /// This is a second part of InventoryForm; InventoryForm.cs does not need to change.
    /// Put this file in the Forms folder.
    /// </summary>
    public partial class InventoryForm
    {
        private bool _maxLimitHooked;

        protected override void OnLoad(EventArgs e)
        {
            if (!_maxLimitHooked)
            {
                // Run the limit check first, then the original save.
                btnSave.Click -= btnSave_Click;
                btnSave.Click += GuardedSave_Click;
                _maxLimitHooked = true;
            }

            base.OnLoad(e);
        }

        private void GuardedSave_Click(object sender, EventArgs e)
        {
            if (!EnsureClockedIn("Inventory"))
                return;

            if (!PassesMaxProductLimit())
                return;

            btnSave_Click(sender, e);
        }

        private bool PassesMaxProductLimit()
        {
            // Only movements that ADD stock are limited.
            bool adding = rbAdjustment.Checked ? rbReturnIn.Checked : rbStockIn.Checked;
            if (!adding)
                return true;

            var selected = cmbProduct.SelectedItem as DataRowView;
            if (selected == null)
                return true;   // the normal "select a product" message is shown by the original save

            int max = ProductLimitSettings.GetMaxProductLimit();
            if (max <= 0)
                return true;   // no limit set

            try
            {
                int productId = Convert.ToInt32(selected.Row["id"]);
                string name = Convert.ToString(selected.Row["name"]);
                int quantity = (int)txtQty.Value;
                int current = ProductLimitSettings.GetProductStock(productId);

                if (current + quantity <= max)
                    return true;

                int remaining = Math.Max(0, max - current);
                string message = remaining == 0
                    ? name + " already holds " + current.ToString("N0") + " pcs, which reaches the max product limit of " +
                      max.ToString("N0") + " pcs.\n\nNo more stock can be added."
                    : "Adding " + quantity.ToString("N0") + " pcs would put " + name + " over the max product limit.\n\n" +
                      "Current stock: " + current.ToString("N0") + " pcs\n" +
                      "Max limit: " + max.ToString("N0") + " pcs\n" +
                      "You can add up to " + remaining.ToString("N0") + " more.";

                MessageBox.Show(message, "Max Product Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQty.Focus();
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("The max product limit could not be checked:\n\n" + ex.Message, "Max Product Limit",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }
    }
}
