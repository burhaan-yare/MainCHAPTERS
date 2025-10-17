using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MainCHAPTERS
{
    public partial class PaintJobEstimator : Form
    {
        public PaintJobEstimator()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            const double COVERAGE_PER_GALLON = 115.0;
            const double HOURS_PER_GALLON = 8.0;
            const double LABOR_COST_PER_HOUR = 20.0;

            // Input variables
            double squareFeet, paintPrice;

            // Validate input
            if (!double.TryParse(txtSqFt.Text, out squareFeet) || squareFeet <= 0)
            {
                MessageBox.Show("Enter a valid, positive number for square feet.");
                return;
            }

            if (!double.TryParse(txtPaintPrice.Text, out paintPrice) || paintPrice <= 0)
            {
                MessageBox.Show("Enter a valid, positive number for paint price.");
                return;
            }

            // Calculations
            double gallonsRequired = Math.Ceiling(squareFeet / COVERAGE_PER_GALLON); // Round up gallons
            double hoursRequired = gallonsRequired * HOURS_PER_GALLON;

            // Optional: Costs
            double paintCost = gallonsRequired * paintPrice;
            double laborCost = hoursRequired * LABOR_COST_PER_HOUR;
            double totalCost = paintCost + laborCost;

            // Display output
            lblGallons.Text = $"Gallons required: {gallonsRequired}";
            lblLaborHours.Text = $"Hours of labor required: {hoursRequired}";

            //// Optional output
            //lblPaintCost.Text = $"Paint cost: {paintCost:C2}";
            //lblLaborCost.Text = $"Labor cost: {laborCost:C2}";
            //lblTotalCost.Text = $"Total cost: {totalCost:C2}";
        }
    }
}
