using System;
using System.Windows.Forms;
using CalculatorPrivateAssembly;

namespace BasicCalculator
{
    public partial class FrmBasicCalculator : Form
    {
        public FrmBasicCalculator()
        {
            InitializeComponent();
        }
        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                float num1 = float.Parse(txtNum1.Text);
                float num2 = float.Parse(txtNum2.Text);
                string op = cboOperator.Text;
                float result = 0;

                switch (op)
                {
                    case " +":
                        result = BasicComputation.Add(num1, num2);
                        break;
                    case " -":
                        result = BasicComputation.Subtract(num1, num2);
                        break;
                    case " *":
                        result = BasicComputation.Multiply(num1, num2);
                        break;
                    case " /":
                        result = BasicComputation.Divide(num1, num2);
                        break;
                    default:
                        MessageBox.Show("Please select an operator.", "Warning",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                }
                txtResult.Text = ("Total\r\n" + result.ToString());
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message, "Math Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
    }
}
