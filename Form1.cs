using System;
using System.Globalization;
using System.Windows.Forms;

namespace SimpleCalculator;

public partial class Form1 : Form
{
    private double resultValue = 0;
    private string operationPerformed = "";
    private bool isOperationPerformed = false;
    private bool isError = false;

    public Form1()
    {
        InitializeComponent();
    }

    private void Button_Click(object sender, EventArgs e)
    {
        if (isError) return;

        Button button = (Button)sender;

        if ((txtDisplay.Text == "0") || (isOperationPerformed))
            txtDisplay.Clear();

        isOperationPerformed = false;
        
        if (button.Text == ".")
        {
            if (!txtDisplay.Text.Contains("."))
                txtDisplay.Text = txtDisplay.Text + button.Text;
            
            if (txtDisplay.Text == ".")
                txtDisplay.Text = "0.";
        }
        else
        {
            txtDisplay.Text = txtDisplay.Text + button.Text;
        }
    }

    private void Operator_Click(object sender, EventArgs e)
    {
        if (isError) return;

        Button button = (Button)sender;

        if (resultValue != 0 && !isOperationPerformed)
        {
            btnEq_Click(sender, e);
        }
        
        if (!isError)
        {
            operationPerformed = button.Text;
            double.TryParse(txtDisplay.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out resultValue);
            isOperationPerformed = true;
        }
    }

    private void btnCE_Click(object sender, EventArgs e)
    {
        if (isError)
        {
            ResetCalculator();
        }
        else
        {
            txtDisplay.Text = "0";
        }
    }

    private void btnC_Click(object sender, EventArgs e)
    {
        ResetCalculator();
    }

    private void btnSign_Click(object sender, EventArgs e)
    {
        if (isError || txtDisplay.Text == "0" || txtDisplay.Text == "0.") return;

        if (txtDisplay.Text.StartsWith("-"))
        {
            txtDisplay.Text = txtDisplay.Text.Substring(1);
        }
        else
        {
            txtDisplay.Text = "-" + txtDisplay.Text;
        }
    }
    
    private void ResetCalculator()
    {
        txtDisplay.Text = "0";
        resultValue = 0;
        operationPerformed = "";
        isOperationPerformed = false;
        isError = false;
    }

    private void btnEq_Click(object sender, EventArgs e)
    {
        if (isError || string.IsNullOrEmpty(operationPerformed)) return;

        if (!double.TryParse(txtDisplay.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double currentValue))
        {
            txtDisplay.Text = "Error";
            isError = true;
            return;
        }

        double result = 0;
        try
        {
            switch (operationPerformed)
            {
                case "+":
                    result = resultValue + currentValue;
                    break;
                case "-":
                    result = resultValue - currentValue;
                    break;
                case "*":
                    result = resultValue * currentValue;
                    break;
                case "/":
                    if (currentValue == 0)
                    {
                        txtDisplay.Text = "Error: Div por cero";
                        isError = true;
                        return;
                    }
                    result = resultValue / currentValue;
                    break;
            }

            if (double.IsInfinity(result) || double.IsNaN(result))
            {
                 txtDisplay.Text = "Error: Desbordamiento";
                 isError = true;
                 return;
            }

            txtDisplay.Text = result.ToString("0.######", CultureInfo.InvariantCulture);
            resultValue = result;
            operationPerformed = "";
            isOperationPerformed = true;
        }
        catch (Exception)
        {
            txtDisplay.Text = "Error";
            isError = true;
        }
    }
}
