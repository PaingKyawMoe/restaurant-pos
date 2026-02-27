namespace POS
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {


        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            data1.Text = DateTime.Now.ToLongTimeString();
        }

        private void data1_Click(object sender, EventArgs e)
        {
            data1.Text = DateTime.Now.ToLongTimeString();
            timer1.Start();
        }

        private void friecb(object sender, EventArgs e)
        {
            if (friescb.Checked == true)
            {
                friestb.Enabled = true;
            }
            else
            {
                friestb.Enabled = false;
                friestb.Text = "0";
            }
        }

        private void salad(object sender, EventArgs e)
        {
            if (saladcb.Checked == true)
            {
                saladtb.Enabled = true;
            }
            else
            {
                saladtb.Enabled = false;
                saladtb.Text = "0";
            }
        }

        private void sandwich(object sender, EventArgs e)
        {
            if (sandwichcb.Checked == true)
            {
                sandwichtb.Enabled = true;
            }
            else
            {
                sandwichtb.Enabled = false;
                sandwichtb.Text = "0";
            }
        }

        private void chicken(object sender, EventArgs e)
        {
            if (chickencb.Checked == true)
            {
                chickentb.Enabled = true;
            }
            else
            {
                chickentb.Enabled = false;
                chickentb.Text = "0";
            }
        }

        private void rice(object sender, EventArgs e)
        {
            if (ricecb.Checked == true)
            {
                ricetb.Enabled = true;
            }
            else
            {
                ricetb.Enabled = false;
                ricetb.Text = "0";
            }
        }

        private void tea(object sender, EventArgs e)
        {
            if (teacb.Checked == true)
            {
                teatb.Enabled = true;
            }
            else
            {
                teatb.Enabled = false;
                teatb.Text = "0";
            }
        }

        private void cola(object sender, EventArgs e)
        {
            if (colacb.Checked == true)
            {
                colatb.Enabled = true;
            }
            else
            {
                colatb.Enabled = false;
                colatb.Text = "0";
            }
        }

        private void water(object sender, EventArgs e)
        {
            if (watercb.Checked == true)
            {
                watertb.Enabled = true;
            }
            else
            {
                watertb.Enabled = false;
                watertb.Text = "0";
            }
        }

        private void orange(object sender, EventArgs e)
        {
            if (orangecb.Checked == true)
            {
                orangetb.Enabled = true;
            }
            else
            {
                orangetb.Enabled = false;
                orangetb.Text = "0";
            }
        }

        private void lemon(object sender, EventArgs e)
        {
            if (lemoncb.Checked == true)
            {
                lemontb.Enabled = true;
            }
            else
            {
                lemontb.Enabled = false;
                lemontb.Text = "0";
            }
        }

        private void pine(object sender, EventArgs e)
        {
            if (pinecb.Checked == true)
            {
                pinetb.Enabled = true;
            }
            else
            {
                pinetb.Enabled = false;
                pinetb.Text = "0";
            }
        }

        private void burger(object sender, EventArgs e)
        {
            if (burgercb.Checked == true)
            {
                burgertb.Enabled = true;
            }
            else
            {
                burgertb.Enabled = false;
                burgertb.Text = "0";
            }
        }

        private void close(object sender, EventArgs e)
        {
            Application.Exit();
        }

        //decare unit pirce for meal and drinks
        double burgerup = 2500, friesup = 1200, saladup = 500, sandwichup = 2000, chickenup = 2000, riceup = 1000;
        double teaup = 1000, colaup = 1000, waterup = 500, orangeup = 1500, lemonup = 1000, pineup = 1500;

        //decare variable for total
        double burgertp, friestp, saladtp, sandwichtp, chickentp, ricetp, teatp, colatp, watertp, orangetp, lemontp, pinetp;
        double subtotalprice = 0, tax, finalprice;

        private void button2_Click(object sender, EventArgs e)
        {
            burgertp = burgerup * Convert.ToDouble(burgertb.Text);
            friestp = friesup * Convert.ToDouble(friestb.Text);
            saladtp = saladup * Convert.ToDouble(saladtb.Text);
            sandwichtp = sandwichup * Convert.ToDouble(sandwichtb.Text);
            chickentp = chickenup * Convert.ToDouble(chickentb.Text);
            ricetp = riceup * Convert.ToDouble(ricetb.Text);

            teatp = teaup * Convert.ToDouble(teatb.Text);
            colatp = colaup * Convert.ToDouble(colatb.Text);
            watertp = waterup * Convert.ToDouble(watertb.Text);
            orangetp = orangeup * Convert.ToDouble(orangetb.Text);
            lemontp = lemonup * Convert.ToDouble(lemontb.Text);
            pinetp = pineup * Convert.ToDouble(pinetb.Text);

            //add to invoice

            invoice.Clear();
            subtotalprice = 0;
            invoice.AppendText(Environment.NewLine);
            invoice.AppendText("\t\t\t BoPaingGyi Restaurant\t" + data1.Text + Environment.NewLine);
            invoice.AppendText("***************************************************************\t\t" + Environment.NewLine);

            // fast meal

            if (friescb.Checked == true)
            {
                invoice.AppendText("\tFries:\t" + friestp + "Ks" + Environment.NewLine);
                subtotalprice = subtotalprice + friestp;
                subtotallbl.Text = "" + subtotalprice;
            }
            if (burgercb.Checked == true)
            {
                invoice.AppendText("\tBurger:\t" + burgertp + "Ks" + Environment.NewLine);
                subtotalprice = subtotalprice + burgertp;
                subtotallbl.Text = "" + subtotalprice;
            }
            if (saladcb.Checked == true)
            {
                invoice.AppendText("\tSalad:\t" + saladtp + "Ks" + Environment.NewLine);
                subtotalprice = subtotalprice + saladtp;
                subtotallbl.Text = "" + subtotalprice;
            }
            if (sandwichcb.Checked == true)
            {
                invoice.AppendText("\tSandwich:\t" + sandwichtp + "Ks" + Environment.NewLine);
                subtotalprice = subtotalprice + sandwichtp;
                subtotallbl.Text = "" + subtotalprice;
            }
            if (chickencb.Checked == true)
            {
                invoice.AppendText("\tChicken:\t" + chickentp + "Ks" + Environment.NewLine);
                subtotalprice = subtotalprice + chickentp;
                subtotallbl.Text = "" + subtotalprice;
            }
            if (ricecb.Checked == true)
            {
                invoice.AppendText("\tRice:\t" + ricetp + "Ks" + Environment.NewLine);
                subtotalprice = subtotalprice + ricetp;
                subtotallbl.Text = "" + subtotalprice;
            }

            // drinks
            if (teacb.Checked == true)
            {
                invoice.AppendText("\tTea:\t" + teatp + "Ks" + Environment.NewLine);
                subtotalprice = subtotalprice + teatp;
                subtotallbl.Text = "" + subtotalprice;
            }
            if (colacb.Checked == true)
            {
                invoice.AppendText("\tCola:\t" + colatp + "Ks" + Environment.NewLine);
                subtotalprice = subtotalprice + colatp;
                subtotallbl.Text = "" + subtotalprice;
            }
            if (watercb.Checked == true)
            {
                invoice.AppendText("\tWater:\t" + watertp + "Ks" + Environment.NewLine);
                subtotalprice = subtotalprice + watertp;
                subtotallbl.Text = "" + subtotalprice;
            }
            if (lemoncb.Checked == true)
            {
                invoice.AppendText("\tLemon:\t" + lemontp + "Ks" + Environment.NewLine);
                subtotalprice = subtotalprice + lemontp;
                subtotallbl.Text = "" + subtotalprice;
            }
            if (orangecb.Checked == true)
            {
                invoice.AppendText("\tOrange\t" + orangetp + "Ks" + Environment.NewLine);
                subtotalprice = subtotalprice + orangetp;
                subtotallbl.Text = "" + subtotalprice;
            }
            if (pinecb.Checked == true)
            {
                invoice.AppendText("\tPineApple:\t" + pinetp + "Ks" + Environment.NewLine);
                subtotalprice = subtotalprice + pinetp;
                subtotallbl.Text = "" + subtotalprice;
            }
            tax = subtotalprice * 0.10;// add tax 10 %
            finalprice = subtotalprice + tax;
            taxlbl.Text = "Ks" + tax;
            finalpricelbl.Text = "Ks" + finalprice;

        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            burgercb.Checked = false;
            friescb.Checked = false;
            saladcb.Checked = false;
            sandwichcb.Checked = false;
            chickencb.Checked = false;
            ricecb.Checked = false;
            teacb.Checked = false;
            colacb.Checked = false;
            lemoncb.Checked = false;
            watercb.Checked = false;
            orangecb.Checked = false;
            pinecb.Checked = false;
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            
            string totalSummary = $"\nSubtotal: {subtotallbl.Text}\nTax: {taxlbl.Text}\nTotal: {finalpricelbl.Text}";
            string fullInvoice = invoice.Text + "\n" + "---------------------------" + totalSummary;

            // Draw it with proper margins
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            e.Graphics.DrawString(fullInvoice, new Font("Century Gothic", 16, FontStyle.Regular), Brushes.Black, new Point(100, 100));
#pragma warning restore CS8602 // Dereference of a possibly null reference.
        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Link the document to the preview dialog
            printPreviewDialog1.Document = printDocument1;

            // Show the preview. Note: ShowDialog() handles the display; 
            // you don't usually need the 'if' check just to see the preview.
            printPreviewDialog1.ShowDialog();
        }
    }
}
