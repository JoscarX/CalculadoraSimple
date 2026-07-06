namespace SimpleCalculator;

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

    private System.Windows.Forms.TextBox txtDisplay;

    private void InitializeComponent()
    {
        this.txtDisplay = new System.Windows.Forms.TextBox();
        this.SuspendLayout();
        
        // 
        // txtDisplay
        // 
        this.txtDisplay.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtDisplay.Location = new System.Drawing.Point(12, 12);
        this.txtDisplay.Name = "txtDisplay";
        this.txtDisplay.ReadOnly = true;
        this.txtDisplay.Size = new System.Drawing.Size(255, 50);
        this.txtDisplay.TabIndex = 0;
        this.txtDisplay.Text = "0";
        this.txtDisplay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        this.txtDisplay.BackColor = System.Drawing.Color.White;

        this.Controls.Add(this.txtDisplay);

        // Buttons layout
        string[] btnLabels = new string[] {
            "CE", "C", "+/-", "/",
            "7", "8", "9", "*",
            "4", "5", "6", "-",
            "1", "2", "3", "+",
            "0", "", ".", "="
        };

        int startX = 12;
        int startY = 80;
        int btnWidth = 60;
        int btnHeight = 60;
        int padding = 5;

        for (int row = 0; row < 5; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                string label = btnLabels[row * 4 + col];
                if (string.IsNullOrEmpty(label)) continue;

                System.Windows.Forms.Button btn = new System.Windows.Forms.Button();
                btn.Text = label;
                btn.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
                btn.TabStop = false; // Prevent focus rectangle from staying on buttons
                
                if (label == "0")
                {
                    btn.Size = new System.Drawing.Size(btnWidth * 2 + padding, btnHeight);
                }
                else
                {
                    btn.Size = new System.Drawing.Size(btnWidth, btnHeight);
                }

                btn.Location = new System.Drawing.Point(startX + col * (btnWidth + padding), startY + row * (btnHeight + padding));
                
                // Add event handlers
                if (label == "C")
                {
                    btn.Click += new System.EventHandler(this.btnC_Click);
                    btn.BackColor = System.Drawing.Color.LightCoral;
                }
                else if (label == "CE")
                {
                    btn.Click += new System.EventHandler(this.btnCE_Click);
                    btn.BackColor = System.Drawing.Color.Orange;
                }
                else if (label == "=")
                {
                    btn.Click += new System.EventHandler(this.btnEq_Click);
                    btn.BackColor = System.Drawing.Color.LightGreen;
                }
                else if (label == "+" || label == "-" || label == "*" || label == "/")
                {
                    btn.Click += new System.EventHandler(this.Operator_Click);
                    btn.BackColor = System.Drawing.Color.LightGray;
                }
                else if (label == "+/-")
                {
                    btn.Click += new System.EventHandler(this.btnSign_Click);
                    btn.BackColor = System.Drawing.Color.WhiteSmoke;
                }
                else
                {
                    btn.Click += new System.EventHandler(this.Button_Click);
                    btn.BackColor = System.Drawing.Color.White;
                }

                this.Controls.Add(btn);
            }
        }

        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(279, 412);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "Form1";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Calculadora";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
