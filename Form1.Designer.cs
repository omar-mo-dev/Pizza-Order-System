namespace PizzaOrderSystem
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Title = new System.Windows.Forms.Label();
            this.lbToppings = new System.Windows.Forms.Label();
            this.lbCurstType = new System.Windows.Forms.Label();
            this.ToppingsResult = new System.Windows.Forms.Label();
            this.lbSize = new System.Windows.Forms.Label();
            this.SizeResult = new System.Windows.Forms.Label();
            this.TypeResult = new System.Windows.Forms.Label();
            this.gbSize = new System.Windows.Forms.GroupBox();
            this.rbLarge = new System.Windows.Forms.RadioButton();
            this.rbMediam = new System.Windows.Forms.RadioButton();
            this.rbSmall = new System.Windows.Forms.RadioButton();
            this.gbCrust = new System.Windows.Forms.GroupBox();
            this.rbThink = new System.Windows.Forms.RadioButton();
            this.rbThin = new System.Windows.Forms.RadioButton();
            this.gbSummary = new System.Windows.Forms.GroupBox();
            this.Result = new System.Windows.Forms.Label();
            this.lbPrice = new System.Windows.Forms.Label();
            this.EatPlaceResult = new System.Windows.Forms.Label();
            this.lbEatPlace = new System.Windows.Forms.Label();
            this.gbToppings = new System.Windows.Forms.GroupBox();
            this.chkSeafood = new System.Windows.Forms.CheckBox();
            this.chkSausages = new System.Windows.Forms.CheckBox();
            this.chkCheese = new System.Windows.Forms.CheckBox();
            this.chkChicken = new System.Windows.Forms.CheckBox();
            this.chkShrimp = new System.Windows.Forms.CheckBox();
            this.chkBeef = new System.Windows.Forms.CheckBox();
            this.gbEatPlace = new System.Windows.Forms.GroupBox();
            this.rbTakeout = new System.Windows.Forms.RadioButton();
            this.rbEatin = new System.Windows.Forms.RadioButton();
            this.btnOrder = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.gbSize.SuspendLayout();
            this.gbCrust.SuspendLayout();
            this.gbSummary.SuspendLayout();
            this.gbToppings.SuspendLayout();
            this.gbEatPlace.SuspendLayout();
            this.SuspendLayout();
            // 
            // Title
            // 
            this.Title.AutoSize = true;
            this.Title.BackColor = System.Drawing.Color.Red;
            this.Title.Font = new System.Drawing.Font("Showcard Gothic", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Title.ForeColor = System.Drawing.Color.Yellow;
            this.Title.Location = new System.Drawing.Point(203, 45);
            this.Title.Name = "Title";
            this.Title.Size = new System.Drawing.Size(454, 60);
            this.Title.TabIndex = 0;
            this.Title.Text = "Make your Pizza";
            // 
            // lbToppings
            // 
            this.lbToppings.AutoSize = true;
            this.lbToppings.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbToppings.Location = new System.Drawing.Point(23, 84);
            this.lbToppings.Name = "lbToppings";
            this.lbToppings.Size = new System.Drawing.Size(81, 16);
            this.lbToppings.TabIndex = 1;
            this.lbToppings.Text = "Toppings: ";

            // 
            // lbCurstType
            // 
            this.lbCurstType.AutoSize = true;
            this.lbCurstType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCurstType.Location = new System.Drawing.Point(23, 187);
            this.lbCurstType.Name = "lbCurstType";
            this.lbCurstType.Size = new System.Drawing.Size(86, 16);
            this.lbCurstType.TabIndex = 2;
            this.lbCurstType.Text = "Crust Type:";
            // 
            // ToppingsResult
            // 
            this.ToppingsResult.Location = new System.Drawing.Point(90, 110);
            this.ToppingsResult.Name = "ToppingsResult";
            this.ToppingsResult.Size = new System.Drawing.Size(200, 39);
            this.ToppingsResult.TabIndex = 3;
            this.ToppingsResult.Text = "No Toppings";

            // 
            // lbSize
            // 
            this.lbSize.AutoSize = true;
            this.lbSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSize.Location = new System.Drawing.Point(28, 39);
            this.lbSize.Name = "lbSize";
            this.lbSize.Size = new System.Drawing.Size(41, 16);
            this.lbSize.TabIndex = 4;
            this.lbSize.Text = "Size:";
            // 
            // SizeResult
            // 
            this.SizeResult.AutoSize = true;
            this.SizeResult.Location = new System.Drawing.Point(75, 42);
            this.SizeResult.Name = "SizeResult";
            this.SizeResult.Size = new System.Drawing.Size(32, 13);
            this.SizeResult.TabIndex = 5;
            this.SizeResult.Text = "Small";
            // 
            // TypeResult
            // 
            this.TypeResult.AutoSize = true;
            this.TypeResult.Location = new System.Drawing.Point(115, 190);
            this.TypeResult.Name = "TypeResult";
            this.TypeResult.Size = new System.Drawing.Size(55, 13);
            this.TypeResult.TabIndex = 6;
            this.TypeResult.Text = "Thin Crust";
            // 
            // gbSize
            // 
            this.gbSize.Controls.Add(this.rbLarge);
            this.gbSize.Controls.Add(this.rbMediam);
            this.gbSize.Controls.Add(this.rbSmall);
            this.gbSize.Location = new System.Drawing.Point(45, 135);
            this.gbSize.Name = "gbSize";
            this.gbSize.Size = new System.Drawing.Size(200, 201);
            this.gbSize.TabIndex = 7;
            this.gbSize.TabStop = false;
            this.gbSize.Text = "Size";
            // 
            // rbLarge
            // 
            this.rbLarge.AutoSize = true;
            this.rbLarge.Location = new System.Drawing.Point(26, 133);
            this.rbLarge.Name = "rbLarge";
            this.rbLarge.Size = new System.Drawing.Size(52, 17);
            this.rbLarge.TabIndex = 2;
            this.rbLarge.TabStop = true;
            this.rbLarge.Tag = "30";
            this.rbLarge.Text = "Large";
            this.rbLarge.UseVisualStyleBackColor = true;
            this.rbLarge.CheckedChanged += new System.EventHandler(this.rbLarge_CheckedChanged);
            // 
            // rbMediam
            // 
            this.rbMediam.AutoSize = true;
            this.rbMediam.Location = new System.Drawing.Point(26, 81);
            this.rbMediam.Name = "rbMediam";
            this.rbMediam.Size = new System.Drawing.Size(62, 17);
            this.rbMediam.TabIndex = 1;
            this.rbMediam.TabStop = true;
            this.rbMediam.Tag = "20";
            this.rbMediam.Text = "Mediam";
            this.rbMediam.UseVisualStyleBackColor = true;
            this.rbMediam.CheckedChanged += new System.EventHandler(this.rbMediam_CheckedChanged);
            // 
            // rbSmall
            // 
            this.rbSmall.AutoSize = true;
            this.rbSmall.Location = new System.Drawing.Point(26, 38);
            this.rbSmall.Name = "rbSmall";
            this.rbSmall.Size = new System.Drawing.Size(50, 17);
            this.rbSmall.TabIndex = 0;
            this.rbSmall.TabStop = true;
            this.rbSmall.Tag = "10";
            this.rbSmall.Text = "Small";
            this.rbSmall.UseVisualStyleBackColor = true;
            this.rbSmall.CheckedChanged += new System.EventHandler(this.rbSmall_CheckedChanged);
            // 
            // gbCrust
            // 
            this.gbCrust.Controls.Add(this.rbThink);
            this.gbCrust.Controls.Add(this.rbThin);
            this.gbCrust.ForeColor = System.Drawing.SystemColors.ControlText;
            this.gbCrust.Location = new System.Drawing.Point(45, 394);
            this.gbCrust.Name = "gbCrust";
            this.gbCrust.Size = new System.Drawing.Size(178, 100);
            this.gbCrust.TabIndex = 8;
            this.gbCrust.TabStop = false;
            this.gbCrust.Tag = "0";
            this.gbCrust.Text = "Crust Type";
            // 
            // rbThink
            // 
            this.rbThink.AutoSize = true;
            this.rbThink.Location = new System.Drawing.Point(21, 68);
            this.rbThink.Name = "rbThink";
            this.rbThink.Size = new System.Drawing.Size(79, 17);
            this.rbThink.TabIndex = 4;
            this.rbThink.TabStop = true;
            this.rbThink.Tag = "20";
            this.rbThink.Text = "Think Crust";
            this.rbThink.UseVisualStyleBackColor = true;
            this.rbThink.CheckedChanged += new System.EventHandler(this.rbThink_CheckedChanged);
            // 
            // rbThin
            // 
            this.rbThin.AutoSize = true;
            this.rbThin.Checked = true;
            this.rbThin.Location = new System.Drawing.Point(21, 29);
            this.rbThin.Name = "rbThin";
            this.rbThin.Size = new System.Drawing.Size(73, 17);
            this.rbThin.TabIndex = 3;
            this.rbThin.TabStop = true;
            this.rbThin.Tag = "10";
            this.rbThin.Text = "Thin Crust";
            this.rbThin.UseVisualStyleBackColor = true;
            this.rbThin.CheckedChanged += new System.EventHandler(this.rbThin_CheckedChanged);
            // 
            // gbSummary
            // 
            this.gbSummary.Controls.Add(this.Result);
            this.gbSummary.Controls.Add(this.lbPrice);
            this.gbSummary.Controls.Add(this.EatPlaceResult);
            this.gbSummary.Controls.Add(this.lbEatPlace);
            this.gbSummary.Controls.Add(this.lbSize);
            this.gbSummary.Controls.Add(this.lbToppings);
            this.gbSummary.Controls.Add(this.SizeResult);
            this.gbSummary.Controls.Add(this.ToppingsResult);
            this.gbSummary.Controls.Add(this.lbCurstType);
            this.gbSummary.Controls.Add(this.TypeResult);
            this.gbSummary.Location = new System.Drawing.Point(530, 136);
            this.gbSummary.Name = "gbSummary";
            this.gbSummary.Size = new System.Drawing.Size(296, 407);
            this.gbSummary.TabIndex = 9;
            this.gbSummary.TabStop = false;
            this.gbSummary.Text = "Order Summary";
            // 
            // Result
            // 
            this.Result.AutoSize = true;
            this.Result.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Result.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.Result.Location = new System.Drawing.Point(136, 326);
            this.Result.Name = "Result";
            this.Result.Size = new System.Drawing.Size(91, 55);
            this.Result.TabIndex = 10;
            this.Result.Tag = "$ 0";
            this.Result.Text = "$ 0";
            // 
            // lbPrice
            // 
            this.lbPrice.AutoSize = true;
            this.lbPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPrice.Location = new System.Drawing.Point(35, 291);
            this.lbPrice.Name = "lbPrice";
            this.lbPrice.Size = new System.Drawing.Size(87, 16);
            this.lbPrice.TabIndex = 9;
            this.lbPrice.Text = "Total Price:";

            // 
            // EatPlaceResult
            // 
            this.EatPlaceResult.AutoSize = true;
            this.EatPlaceResult.Location = new System.Drawing.Point(135, 258);
            this.EatPlaceResult.Name = "EatPlaceResult";
            this.EatPlaceResult.Size = new System.Drawing.Size(35, 13);
            this.EatPlaceResult.TabIndex = 8;
            this.EatPlaceResult.Text = "Eat In";
            // 
            // lbEatPlace
            // 
            this.lbEatPlace.AutoSize = true;
            this.lbEatPlace.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbEatPlace.Location = new System.Drawing.Point(28, 230);
            this.lbEatPlace.Name = "lbEatPlace";
            this.lbEatPlace.Size = new System.Drawing.Size(106, 16);
            this.lbEatPlace.TabIndex = 7;
            this.lbEatPlace.Text = "Where To Eat:";
            // 
            // gbToppings
            // 
            this.gbToppings.Controls.Add(this.chkSeafood);
            this.gbToppings.Controls.Add(this.chkSausages);
            this.gbToppings.Controls.Add(this.chkCheese);
            this.gbToppings.Controls.Add(this.chkChicken);
            this.gbToppings.Controls.Add(this.chkShrimp);
            this.gbToppings.Controls.Add(this.chkBeef);
            this.gbToppings.Location = new System.Drawing.Point(273, 135);
            this.gbToppings.Name = "gbToppings";
            this.gbToppings.Size = new System.Drawing.Size(214, 187);
            this.gbToppings.TabIndex = 9;
            this.gbToppings.TabStop = false;
            this.gbToppings.Text = "Toppings";
            // 
            // chkSeafood
            // 
            this.chkSeafood.AutoSize = true;
            this.chkSeafood.Location = new System.Drawing.Point(115, 111);
            this.chkSeafood.Name = "chkSeafood";
            this.chkSeafood.Size = new System.Drawing.Size(66, 17);
            this.chkSeafood.TabIndex = 5;
            this.chkSeafood.Tag = "5";
            this.chkSeafood.Text = "Seafood";
            this.chkSeafood.UseVisualStyleBackColor = true;
            this.chkSeafood.CheckedChanged += new System.EventHandler(this.chkSeafood_CheckedChanged);
            // 
            // chkSausages
            // 
            this.chkSausages.AutoSize = true;
            this.chkSausages.Location = new System.Drawing.Point(115, 75);
            this.chkSausages.Name = "chkSausages";
            this.chkSausages.Size = new System.Drawing.Size(73, 17);
            this.chkSausages.TabIndex = 4;
            this.chkSausages.Tag = "5";
            this.chkSausages.Text = "Sausages";
            this.chkSausages.UseVisualStyleBackColor = true;
            this.chkSausages.CheckedChanged += new System.EventHandler(this.chkSausages_CheckedChanged);
            // 
            // chkCheese
            // 
            this.chkCheese.AutoSize = true;
            this.chkCheese.Location = new System.Drawing.Point(115, 38);
            this.chkCheese.Name = "chkCheese";
            this.chkCheese.Size = new System.Drawing.Size(62, 17);
            this.chkCheese.TabIndex = 3;
            this.chkCheese.Tag = "5";
            this.chkCheese.Text = "Cheese";
            this.chkCheese.UseVisualStyleBackColor = true;
            this.chkCheese.CheckedChanged += new System.EventHandler(this.chkCheese_CheckedChanged);
            // 
            // chkChicken
            // 
            this.chkChicken.AutoSize = true;
            this.chkChicken.Location = new System.Drawing.Point(7, 111);
            this.chkChicken.Name = "chkChicken";
            this.chkChicken.Size = new System.Drawing.Size(65, 17);
            this.chkChicken.TabIndex = 2;
            this.chkChicken.Tag = "5";
            this.chkChicken.Text = "Chicken";
            this.chkChicken.UseVisualStyleBackColor = true;
            this.chkChicken.CheckedChanged += new System.EventHandler(this.chkChicken_CheckedChanged);
            // 
            // chkShrimp
            // 
            this.chkShrimp.AutoSize = true;
            this.chkShrimp.Location = new System.Drawing.Point(7, 75);
            this.chkShrimp.Name = "chkShrimp";
            this.chkShrimp.Size = new System.Drawing.Size(58, 17);
            this.chkShrimp.TabIndex = 1;
            this.chkShrimp.Tag = "5";
            this.chkShrimp.Text = "Shrimp";
            this.chkShrimp.UseVisualStyleBackColor = true;
            this.chkShrimp.CheckedChanged += new System.EventHandler(this.chkShrimp_CheckedChanged);
            // 
            // chkBeef
            // 
            this.chkBeef.AutoSize = true;
            this.chkBeef.Location = new System.Drawing.Point(7, 39);
            this.chkBeef.Name = "chkBeef";
            this.chkBeef.Size = new System.Drawing.Size(48, 17);
            this.chkBeef.TabIndex = 0;
            this.chkBeef.Tag = "5";
            this.chkBeef.Text = "Beef";
            this.chkBeef.UseVisualStyleBackColor = true;
            this.chkBeef.CheckedChanged += new System.EventHandler(this.chkBeef_CheckedChanged);
            // 
            // gbEatPlace
            // 
            this.gbEatPlace.Controls.Add(this.rbTakeout);
            this.gbEatPlace.Controls.Add(this.rbEatin);
            this.gbEatPlace.Location = new System.Drawing.Point(273, 394);
            this.gbEatPlace.Name = "gbEatPlace";
            this.gbEatPlace.Size = new System.Drawing.Size(188, 75);
            this.gbEatPlace.TabIndex = 9;
            this.gbEatPlace.TabStop = false;
            this.gbEatPlace.Text = "Where To Eat";
            // 
            // rbTakeout
            // 
            this.rbTakeout.AutoSize = true;
            this.rbTakeout.Location = new System.Drawing.Point(115, 29);
            this.rbTakeout.Name = "rbTakeout";
            this.rbTakeout.Size = new System.Drawing.Size(70, 17);
            this.rbTakeout.TabIndex = 4;
            this.rbTakeout.TabStop = true;
            this.rbTakeout.Text = "Take Out";
            this.rbTakeout.UseVisualStyleBackColor = true;
            this.rbTakeout.CheckedChanged += new System.EventHandler(this.rbTakeout_CheckedChanged);
            // 
            // rbEatin
            // 
            this.rbEatin.AutoSize = true;
            this.rbEatin.Location = new System.Drawing.Point(9, 29);
            this.rbEatin.Name = "rbEatin";
            this.rbEatin.Size = new System.Drawing.Size(53, 17);
            this.rbEatin.TabIndex = 3;
            this.rbEatin.TabStop = true;
            this.rbEatin.Text = "Eat In";
            this.rbEatin.UseVisualStyleBackColor = true;
            this.rbEatin.CheckedChanged += new System.EventHandler(this.rbEatin_CheckedChanged);
            // 
            // btnOrder
            // 
            this.btnOrder.Location = new System.Drawing.Point(273, 488);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(88, 33);
            this.btnOrder.TabIndex = 10;
            this.btnOrder.Text = "Order Pizza";
            this.btnOrder.UseVisualStyleBackColor = true;
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(388, 488);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(88, 33);
            this.btnReset.TabIndex = 11;
            this.btnReset.Text = "Reset Form";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.ClientSize = new System.Drawing.Size(886, 617);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnOrder);
            this.Controls.Add(this.gbEatPlace);
            this.Controls.Add(this.gbToppings);
            this.Controls.Add(this.gbSummary);
            this.Controls.Add(this.gbCrust);
            this.Controls.Add(this.gbSize);
            this.Controls.Add(this.Title);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbSize.ResumeLayout(false);
            this.gbSize.PerformLayout();
            this.gbCrust.ResumeLayout(false);
            this.gbCrust.PerformLayout();
            this.gbSummary.ResumeLayout(false);
            this.gbSummary.PerformLayout();
            this.gbToppings.ResumeLayout(false);
            this.gbToppings.PerformLayout();
            this.gbEatPlace.ResumeLayout(false);
            this.gbEatPlace.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Title;
        private System.Windows.Forms.Label lbToppings;
        private System.Windows.Forms.Label lbCurstType;
        private System.Windows.Forms.Label ToppingsResult;
        private System.Windows.Forms.Label lbSize;
        private System.Windows.Forms.Label SizeResult;
        private System.Windows.Forms.Label TypeResult;
        private System.Windows.Forms.GroupBox gbSize;
        private System.Windows.Forms.RadioButton rbLarge;
        private System.Windows.Forms.RadioButton rbMediam;
        private System.Windows.Forms.RadioButton rbSmall;
        private System.Windows.Forms.GroupBox gbCrust;
        private System.Windows.Forms.GroupBox gbSummary;
        private System.Windows.Forms.GroupBox gbToppings;
        private System.Windows.Forms.GroupBox gbEatPlace;
        private System.Windows.Forms.RadioButton rbThink;
        private System.Windows.Forms.RadioButton rbThin;
        private System.Windows.Forms.CheckBox chkSeafood;
        private System.Windows.Forms.CheckBox chkSausages;
        private System.Windows.Forms.CheckBox chkCheese;
        private System.Windows.Forms.CheckBox chkChicken;
        private System.Windows.Forms.CheckBox chkShrimp;
        private System.Windows.Forms.CheckBox chkBeef;
        private System.Windows.Forms.RadioButton rbTakeout;
        private System.Windows.Forms.RadioButton rbEatin;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lbEatPlace;
        private System.Windows.Forms.Label EatPlaceResult;
        private System.Windows.Forms.Label lbPrice;
        private System.Windows.Forms.Label Result;
    }
}

