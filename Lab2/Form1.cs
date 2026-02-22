namespace Lab2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryGetNumber(txtA1, out double a1)) return;
            if (!TryGetNumber(txtB1, out double b1)) return;
            if (!TryGetNumber(txtA2, out double a2)) return;
            if (!TryGetNumber(txtB2, out double b2)) return;

            ComplexNumber z1 = new ComplexNumber(a1, b1);
            ComplexNumber z2 = new ComplexNumber(a2, b2);

            lblResult.Text = z1.Add(z2).ToString();
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            if (!TryGetNumber(txtA1, out double a1)) return;
            if (!TryGetNumber(txtB1, out double b1)) return;
            if (!TryGetNumber(txtA2, out double a2)) return;
            if (!TryGetNumber(txtB2, out double b2)) return;

            ComplexNumber z1 = new ComplexNumber(a1, b1);
            ComplexNumber z2 = new ComplexNumber(a2, b2);

            lblResult.Text = z1.Subtract(z2).ToString();
        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            if (!TryGetNumber(txtA1, out double a1)) return;
            if (!TryGetNumber(txtB1, out double b1)) return;
            if (!TryGetNumber(txtA2, out double a2)) return;
            if (!TryGetNumber(txtB2, out double b2)) return;

            ComplexNumber z1 = new ComplexNumber(a1, b1);
            ComplexNumber z2 = new ComplexNumber(a2, b2);

            lblResult.Text = z1.Multiply(z2).ToString();
        }

        private bool TryGetNumber(TextBox textBox, out double value)
        {
            value = 0;

            if (string.IsNullOrWhiteSpace(textBox.Text) ||
                !double.TryParse(textBox.Text, out value))
            {
                MessageBox.Show(
                    "Введіть, будь ласка, число",
                    "Помилка введення",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                textBox.Focus();
                return false;
            }

            return true;
        }
    }
}
