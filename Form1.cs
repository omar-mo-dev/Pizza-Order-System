using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace PizzaOrderSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void UpdateCrustType()
        {
            UpdatePrice();
            if (rbThin.Checked)
            {
                TypeResult.Text = rbThin.Text;
            }
            else
            {
                TypeResult.Text = rbThink.Text;
            }
           
        }

        private void UpdateWhereToEat()
        {
            if(rbEatin.Checked)
            {
                TypeResult.Text = rbEatin.Text;
            }

            else
            {
                TypeResult.Text = rbTakeout.Text;
            }
        }
        private float CalculateSizePrice()
        {
            if(rbSmall.Checked)
            {
                return Convert.ToSingle(rbSmall.Tag);
            }

            else if(rbMediam.Checked)
            {
                return Convert.ToSingle(rbMediam.Tag);
            }

            else
            {
                return Convert.ToSingle(rbLarge.Tag);
            }
        }

        private float CalculateCrustType()
        {
            if(rbThin.Checked)
            {
                return Convert.ToSingle(rbThin.Tag);
            }

            else
            {
                return Convert.ToSingle(rbThink.Tag);
            }

        }


        private float CalculateToppingsPrice()
        {
            float Price = 0;
            if(chkBeef.Checked)
            {
                Price += Convert.ToSingle(chkBeef.Tag);
            }

            if (chkShrimp.Checked)
            {
                Price += Convert.ToSingle(chkShrimp.Tag);
            }

            if (chkCheese.Checked)
            {
                Price += Convert.ToSingle(chkCheese.Tag);
            }

            if (chkChicken.Checked)
            {
                Price += Convert.ToSingle(chkChicken.Tag);
            }

            if (chkSausages.Checked)
            {
                Price += Convert.ToSingle(chkSausages.Tag);
            }

            if (chkSeafood.Checked)
            {
                Price += Convert.ToSingle(chkSeafood.Tag);
            }

            return Price;
        }

        private float TotalPrice()
        {
            return CalculateSizePrice() + CalculateCrustType() + CalculateToppingsPrice();
        }

        private void UpdatePrice()
        {
            Result.Text = "$ " + TotalPrice().ToString();
        }
       private void UpdateSize()
        {
           
            if (rbSmall.Checked)
            {
                SizeResult.Text = rbSmall.Text;
            }

            else if(rbMediam.Checked)
            {
                SizeResult.Text = rbMediam.Text;
            }

            else
            {
                SizeResult.Text = rbLarge.Text;
            }

            UpdatePrice();
        }

       private void UpdateToppings()
        {
            UpdatePrice();
            string Toppings = "";

            if(chkBeef.Checked)
            {
                if (Toppings == "")
                    Toppings = chkBeef.Text;
                else
                    Toppings += ", Beef";
            }

            if (chkCheese.Checked)
            {
                if (Toppings == "")
                    Toppings = chkCheese.Text;
                else
                    Toppings += ", Cheese";
            }

            if (chkShrimp.Checked)
            {
                if (Toppings == "")
                    Toppings = chkShrimp.Text;
                else
                    Toppings += ", Shrimp";
            }

            if (chkSausages.Checked)
            {
                if (Toppings == "")
                    Toppings = chkSausages.Text;
                else
                    Toppings += ", Sausages";
            }

            if (chkChicken.Checked)
            {
                if (Toppings == "")
                    Toppings = chkChicken.Text;
                else
                    Toppings += ", Chicken";
            }

           

            if (chkSeafood.Checked)
            {
                if (Toppings == "")
                    Toppings = chkSeafood.Text;
                else
                    Toppings += ", Seafood";
            }


            if (Toppings == "")
                Toppings = "No Toppings";

           ToppingsResult.Text = Toppings;

        }
      

        private void DisableAll()
        {
           gbSize.Enabled = false;

           gbCrust.Enabled = false;

           gbToppings.Enabled = false;

           gbEatPlace.Enabled = false;

            btnOrder.Enabled = false;
        }


        private void ResetForm()
        {
            gbSize.Enabled = true;

            gbCrust.Enabled = true;

            gbToppings.Enabled = true;

            gbEatPlace.Enabled = true;

            btnOrder.Enabled = true;

            rbSmall.Checked = true;
            rbThin.Checked = true;
            chkBeef.Checked = false;
            chkCheese.Checked = false;
            chkShrimp.Checked = false;
            chkSeafood.Checked = false;
            chkSausages.Checked = false;
            chkChicken.Checked = false;
            rbEatin.Checked = true;
            UpdatePrice();
        }
        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbMediam_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbThin_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustType();
        }

   
        private void rbThink_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustType();
        }

        private void chkBeef_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkShrimp_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkChicken_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkCheese_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkSausages_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkSeafood_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void rbEatin_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Pizza Order System";
            UpdatePrice();
        }

        private void rbTakeout_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            if((MessageBox.Show("Confirm Order","Confirm",MessageBoxButtons.OKCancel
                ,MessageBoxIcon.Question,MessageBoxDefaultButton.Button1) == DialogResult.OK))
            {
                MessageBox.Show("Order Placed Successfully","Confirm",MessageBoxButtons.OK
                    , MessageBoxIcon.Information);
                DisableAll();
            }

            else
            {
                MessageBox.Show("You must confirm your order", "Confirm", MessageBoxButtons.OK
                    , MessageBoxIcon.Exclamation);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
    }
}
