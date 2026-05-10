using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATENDIDO_IT201WMT_LABACT1_FINAL
{
    public partial class frmParkingSystem : Form
    {
        string selectedSlot = "";
        double totalFee = 0;
        double overtimeFee = 0;
        public frmParkingSystem()
        {
            InitializeComponent();

            cmbDiscount.Items.Add("None");
            cmbDiscount.Items.Add("Senior Citizen - 20%");
            cmbDiscount.Items.Add("PWD - 20%");
            cmbDiscount.SelectedIndex = 0;

            foreach (Control ctrl in grpParkingStatus.Controls)
            {
                if (ctrl is Button)
                {
                    ctrl.Click += SlotButton_Click;
                }
            }
        }
        private void SlotButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (btn.BackColor == Color.Red)
            {
                MessageBox.Show("Slot already occupied!");
                return;
            }

            selectedSlot = btn.Text;
            txtAssignedSlot.Text = selectedSlot;

            btn.BackColor = Color.Red;
        }

        private void btnRegisterVehicle_Click(object sender, EventArgs e)
        {
            if (txtPlateNumber.Text == "" ||
                txtVehicleType.Text == "" ||
                txtHoursParked.Text == "" ||
                txtAssignedSlot.Text == "")
            {
                MessageBox.Show("Please complete all fields.");
                return;
            }

            int hours;

            if (!int.TryParse(txtHoursParked.Text, out hours))
            {
                MessageBox.Show("Invalid hours.");
                return;
            }

            // Fees
            double standardFee = hours * 30;
            double serviceCharge = 20;

            // Overtime fee if more than 8 hours
            if (hours > 8)
            {
                overtimeFee = (hours - 8) * 15;
            }
            else
            {
                overtimeFee = 0;
            }

            // TOTAL
            totalFee = standardFee + serviceCharge + overtimeFee;

            // Display Transaction
            lblPlateNumber.Text = txtPlateNumber.Text;
            lblVehicleInfo.Text = txtVehicleType.Text;
            lblDuration.Text = hours + " hrs";
            lblSlot.Text = txtAssignedSlot.Text;
            lblOvertimeFee.Text = "₱" + overtimeFee.ToString();

            // Display Fees
            lblStandardFee.Text = "₱" + standardFee.ToString();
            lblServiceCharge.Text = "₱" + serviceCharge.ToString();
            lblTotal.Text = "₱" + totalFee.ToString();

            // Occupy Slot
            foreach (Control ctrl in grpParkingStatus.Controls)
            {
                if (ctrl is Button && ctrl.Text == selectedSlot)
                {
                    ctrl.BackColor = Color.Red;
                }
            }

            MessageBox.Show("Vehicle Registered Successfully!");
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in grpParkingStatus.Controls)
            {
                if (ctrl is Button && ctrl.Text == txtAssignedSlot.Text)
                {
                    ctrl.BackColor = Color.Lime;
                }
            }

            MessageBox.Show("Slot Updated!");
        }

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            double payAmount;

            if (!double.TryParse(txtPayAmount.Text, out payAmount))
            {
                MessageBox.Show("Invalid payment amount.");
                return;
            }

            double discountedTotal = totalFee;

            if (cmbDiscount.Text.Contains("20%"))
            {
                discountedTotal = totalFee * 0.80; // Apply 20% discount
            }

            if (payAmount < discountedTotal)
            {
                MessageBox.Show("Insufficient payment.");
                return;
            }

            double change = payAmount - discountedTotal;

            lblTotal.Text = "₱" + discountedTotal.ToString("0.00");
            lblChange.Text = "₱" + change.ToString("0.00");

            MessageBox.Show("Payment processed successfully!");
        }

        private void btnGenerateReceipt_Click(object sender, EventArgs e)
        {
            rtbReceipt.Clear();

            rtbReceipt.AppendText("===== PARKING RECEIPT =====\n\n");
            rtbReceipt.AppendText("Plate Number : " + lblPlateNumber.Text + "\n");
            rtbReceipt.AppendText("Vehicle Type : " + lblVehicleInfo.Text + "\n");
            rtbReceipt.AppendText("Duration     : " + lblDuration.Text + "\n");
            rtbReceipt.AppendText("Slot         : " + lblSlot.Text + "\n");
            rtbReceipt.AppendText("Overtime Fee : " + lblOvertimeFee.Text + "\n");
            rtbReceipt.AppendText("Total Fee    : " + lblTotal.Text + "\n");
            rtbReceipt.AppendText("Discount     : " + cmbDiscount.Text + "\n");
            rtbReceipt.AppendText("Change       : " + lblChange.Text + "\n");
            rtbReceipt.AppendText("\n===========================\n");
            rtbReceipt.AppendText("Thank You!");
        }

        private void btnClearForm_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in grpParkingStatus.Controls)
            {
                if (ctrl is Button && ctrl.Text == lblSlot.Text)
                {
                    ctrl.BackColor = Color.Lime;
                }
            }

            lblSlot.Text = "";
            txtPlateNumber.Clear();
            txtVehicleType.Clear();
            txtHoursParked.Clear();
            txtAssignedSlot.Clear();
            txtPayAmount.Clear();

            lblPlateNumber.Text = "";
            lblVehicleInfo.Text = "";
            lblDuration.Text = "";
            lblSlot.Text = "";
            lblOvertimeFee.Text = "0";

            lblStandardFee.Text = "0";
            lblServiceCharge.Text = "0";
            lblTotal.Text = "0";
            lblChange.Text = "0";

            rtbReceipt.Clear();

            cmbDiscount.SelectedIndex = 0;

            selectedSlot = "";
            totalFee = 0;
        }
    }
}