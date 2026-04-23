using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LifeDecisionSupportSystem_FunctionBased
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            lblAffordabilityResult.Text = string.Empty;
            lblPriorityResult.Text = string.Empty;
            lblRiskResult.Text = string.Empty;
            lblDecisionResult.Text = string.Empty;
            lblExplanationResult.Text = string.Empty;

            evaluationPanel.Visible = false;
            lblExplanationResult.BorderStyle = BorderStyle.None;
        }

        //Input Validation
        private bool IsEmpty(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }

        private bool IsNumeric(string input)
        {
            double result;
            return double.TryParse(input, out result) && result >= 0;
        }

        private bool ValidateInputs()
        {
            if (IsEmpty(txtBudget.Text) || IsEmpty(txtCost.Text) || IsEmpty(txtImportance.Text)
                || cmbUrgency.SelectedIndex < 0 || cmbRisk.SelectedIndex < 0)
            {
                MessageBox.Show("Please fill in all fields.", "Missing Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!IsNumeric(txtBudget.Text))
            {
                MessageBox.Show("Budget must be a valid positive number.", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!IsNumeric(txtCost.Text))
            {
                MessageBox.Show("Estimated Cost must be a valid positive number.", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!IsNumeric(txtImportance.Text))
            {
                MessageBox.Show("Importance must be a number from 1 to 10.", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            int importance = int.Parse(txtImportance.Text);
            if (importance < 1 || importance > 10)
            {
                MessageBox.Show("Importance must be between 1 and 10.", "Out of Range",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        //Financial Feasibility
        private string CheckAffordability(double budget, double cost)
        {
            double ratio = budget / cost;

            if (ratio >= 1.2)
                return "Affordable";
            else if (ratio >= 1.0)
                return "Not Affordable";
            else
                return "Critical";
        }

        //Priority Score
        private int ComputePriority(int importance, string urgency)
        {
            int urgencyWeight;

            if (urgency == "High")
                urgencyWeight = 3;
            else if (urgency == "Medium")
                urgencyWeight = 2;
            else
                urgencyWeight = 1;

            return importance * urgencyWeight * 10;
        }

        //Risk Evaluation
        private string EvaluateRisk(string riskLevel)
        {
            if (riskLevel == "Low")
                return "Safe";
            else if (riskLevel == "Medium")
                return "Moderate";
            else
                return "High Risk";
        }

        //Decision Engine
        private string GenerateDecision(string affordability, 
            int priorityScore, string riskEvaluation)
        {
            if (affordability == "Critical" && riskEvaluation == "High Risk")
                return "Not Recommended";

            if (affordability == "Critical" && priorityScore < 150)
                return "Not Recommended";

            if (affordability == "Not Affordable" && riskEvaluation == "High Risk")
                return "Delay Decision";

            if (affordability == "Critical" && priorityScore >= 150)
                return "Delay Decision";

            if (affordability == "Affordable" && riskEvaluation == "Safe" && priorityScore >= 150)
                return "Proceed Immediately";

            if (affordability == "Affordable" && priorityScore >= 200)
                return "Proceed Immediately";

            if (affordability == "Affordable" || priorityScore >= 150)
                return "Proceed with Caution";

            return "Delay Decision";
        }

        //Explanation Generator
        private string GenerateExplanation(string affordability, 
            int priorityScore, string riskEvaluation, string decision)
        {
            string explanation = "";

            if (affordability == "Affordable")
                explanation += "Your budget comfortably covers the cost. ";
            else if (affordability == "Not Affordable")
                explanation += "Your budget is tight and barely covers the cost. ";
            else
                explanation += "Your budget is critically below the required cost. ";

            if (priorityScore >= 200)
                explanation += "This decision has very high priority. ";
            else if (priorityScore >= 150)
                explanation += "This decision has moderate-to-high priority. ";
            else
                explanation += "This decision has low urgency or importance. ";

            if (riskEvaluation == "Safe")
                explanation += "The risk level is manageable. ";
            else if (riskEvaluation == "Moderate")
                explanation += "There is some risk involved. ";
            else
                explanation += "High risk is involved; plan carefully. ";

            if (decision == "Proceed Immediately")
                explanation += "All factors are favorable — you may proceed confidently.";
            else if (decision == "Proceed with Caution")
                explanation += "Consider addressing risk factors before fully committing.";
            else if (decision == "Delay Decision")
                explanation += "It is advisable to wait until conditions improve.";
            else
                explanation += "This decision is not recommended at this time.";

            return explanation;
        }

        //Display
        private void DisplayResult(string affordability, int priorityScore,
            string riskEvaluation, string decision, string explanation)
        {
            lblAffordabilityResult.Text = affordability;
            lblPriorityResult.Text = priorityScore.ToString();
            lblRiskResult.Text = riskEvaluation;
            lblDecisionResult.Text = decision;
            lblExplanationResult.Text = explanation;
        }

        //Reset
        private void ResetForm()
        {
            txtBudget.Clear();
            txtCost.Clear();
            txtImportance.Clear();
            cmbUrgency.SelectedIndex = -1;
            cmbRisk.SelectedIndex = -1;

            lblAffordabilityResult.Text = "";
            lblPriorityResult.Text = "";
            lblRiskResult.Text = "";
            lblDecisionResult.Text = "";
            lblExplanationResult.Text = "";
        }

        //Button Events
        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            double budget = double.Parse(txtBudget.Text);
            double cost = double.Parse(txtCost.Text);
            int importance = int.Parse(txtImportance.Text);
            string urgency = cmbUrgency.SelectedItem.ToString();
            string risk = cmbRisk.SelectedItem.ToString();

            string affordability = CheckAffordability(budget, cost);
            int priorityScore = ComputePriority(importance, urgency);
            string riskEvaluation = EvaluateRisk(risk);
            string decision = GenerateDecision(affordability, priorityScore, riskEvaluation);
            string explanation = GenerateExplanation(affordability, priorityScore, riskEvaluation, decision);

            DisplayResult(affordability, priorityScore, riskEvaluation, decision, explanation);
            evaluationPanel.Visible = true;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
    }
}
