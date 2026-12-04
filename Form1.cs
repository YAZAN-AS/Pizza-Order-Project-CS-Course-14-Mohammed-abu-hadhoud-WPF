using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MHD_C14_Pizza_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        float GetSelectedSizePrice()
        {
            if (rbSmall.Checked)
                return Convert.ToSingle(rbSmall.Tag);
            else if (rbMedium.Checked)
                return Convert.ToSingle(rbMedium.Tag);
            else
                return Convert.ToSingle(rbLarge.Tag);
        }
        float GetSelectedCrustPrice()
        {
            if (rbThin.Checked)
                return Convert.ToSingle(rbThin.Tag);
            else
                return Convert.ToSingle(rbThick.Tag);
        }
        float CalculateToppingsPrice()
        {
            float price = 0;
            if (chkExtraCheese.Checked) price += Convert.ToSingle(chkExtraCheese.Tag);
            if (chkGreenPeppers.Checked) price += Convert.ToSingle(chkGreenPeppers.Tag);
            if (chkMushrooms.Checked) price += Convert.ToSingle(chkMushrooms.Tag);
            if (chkOlives.Checked) price += Convert.ToSingle(chkOlives.Tag);
            if (chkOnion.Checked) price += Convert.ToSingle(chkOnion.Tag);
            if (chkTomatoes.Checked) price += Convert.ToSingle(chkTomatoes.Tag);
            return price;
        }
        float CalculateTotalPrice()
        {
            return (GetSelectedSizePrice() +
                GetSelectedCrustPrice() + CalculateToppingsPrice())*(int)numericUpDown1.Value;
        }
        void UpdateTotalPrice()
        {
            lbTotalPrice.Text="$"+CalculateTotalPrice().ToString();
        }
        void UpdateSize()
        {
            UpdateTotalPrice();

            if (rbSmall.Checked)
            {
                lbSizeType.Text = "Small";
                return;
            }  

            if (rbMedium.Checked)
            {
                lbSizeType.Text = "Medium";
                return;
            }

            if (rbLarge.Checked)
            {
                lbSizeType.Text = "Large";
            }

        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbMedium_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        void UpdateCrust()
        {
            UpdateTotalPrice();

            if (rbThin.Checked)
            {
                lbCrustType.Text = "Thin Crust";
                return;
            }

            if (rbThick.Checked)
            {
                lbCrustType.Text = "Thick Crust";
                return;
            }
        }

        private void rbThin_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rbThick_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        void UpdateToppings()
        {
            UpdateTotalPrice();

            string sToppings = "";

            if (chkExtraCheese.Checked) sToppings += "Extra Cheese";
            if (chkOnion.Checked) sToppings += ", Onion";
            if (chkMushrooms.Checked) sToppings += ", Mushrooms";
            if (chkOlives.Checked) sToppings += ", Olives";
            if (chkTomatoes.Checked) sToppings += ", Tomatoes";
            if (chkGreenPeppers.Checked) sToppings += ", Green Peppers";

            if(sToppings.StartsWith(","))
            {
                sToppings=sToppings.Substring(1,sToppings.Length-1).Trim();
            }

            if (sToppings == "")
                sToppings = "No Toppings";

            lblToppings.Text = sToppings;
        }

        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel)
                == DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully", "Success"
                    , MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnOrderPizza.Enabled= false;
                gbSize.Enabled= false;
                gbToppings.Enabled= false;
                gbCrustType.Enabled= false;
                gbWhereToEat.Enabled= false;
            }
        }

        private void chkCheese_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        void UpdateWhereToEat()
        {
            if (rbEatIn.Checked) lbChooseWhereToEat.Text = "Eat In";
            else lbChooseWhereToEat.Text = "Take Out";
        }

        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        void ResetForm()
        {
            gbSize.Enabled = true;
            gbToppings.Enabled = true;
            gbCrustType.Enabled = true;
            gbWhereToEat.Enabled = true;

            rbMedium.Checked= true;

            chkExtraCheese.Checked = false;
            chkGreenPeppers.Checked = false;
            chkMushrooms.Checked = false;
            chkOlives.Checked = false;
            chkTomatoes.Checked = false;
            chkOnion.Checked = false;

            rbThin.Checked = true;

            rbEatIn.Checked= true;
        }
        void UpdateOrderSummary()
        {
            UpdateSize();
            UpdateToppings();
            UpdateCrust();
            UpdateWhereToEat();
            UpdateTotalPrice();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
            UpdateOrderSummary();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
        }
    }
}