namespace LifeDecisionSupportSystem_FunctionBased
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
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtBudget = new System.Windows.Forms.TextBox();
            this.txtCost = new System.Windows.Forms.TextBox();
            this.txtImportance = new System.Windows.Forms.TextBox();
            this.cmbUrgency = new System.Windows.Forms.ComboBox();
            this.cmbRisk = new System.Windows.Forms.ComboBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.btnEvaluate = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.evaluationPanel = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lblAffordabilityResult = new System.Windows.Forms.Label();
            this.lblRiskResult = new System.Windows.Forms.Label();
            this.lblPriorityResult = new System.Windows.Forms.Label();
            this.lblDecisionResult = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.lblExplanationResult = new System.Windows.Forms.RichTextBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.evaluationPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(146, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(391, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Life Decision Support System";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkSlateGray;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(683, 80);
            this.panel1.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(33, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "Budget (₱):";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(33, 86);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 17);
            this.label3.TabIndex = 3;
            this.label3.Text = "Extimated Cost (₱):";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(33, 124);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 17);
            this.label4.TabIndex = 4;
            this.label4.Text = "Urgency Level:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(33, 162);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(115, 17);
            this.label5.TabIndex = 5;
            this.label5.Text = "Importance (1-10):";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(33, 200);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 17);
            this.label6.TabIndex = 6;
            this.label6.Text = "Risk Level:";
            // 
            // txtBudget
            // 
            this.txtBudget.Location = new System.Drawing.Point(203, 44);
            this.txtBudget.Name = "txtBudget";
            this.txtBudget.Size = new System.Drawing.Size(300, 25);
            this.txtBudget.TabIndex = 0;
            // 
            // txtCost
            // 
            this.txtCost.Location = new System.Drawing.Point(203, 82);
            this.txtCost.Name = "txtCost";
            this.txtCost.Size = new System.Drawing.Size(300, 25);
            this.txtCost.TabIndex = 1;
            // 
            // txtImportance
            // 
            this.txtImportance.Location = new System.Drawing.Point(203, 158);
            this.txtImportance.Name = "txtImportance";
            this.txtImportance.Size = new System.Drawing.Size(300, 25);
            this.txtImportance.TabIndex = 3;
            // 
            // cmbUrgency
            // 
            this.cmbUrgency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUrgency.FormattingEnabled = true;
            this.cmbUrgency.Items.AddRange(new object[] {
            "Low",
            "Medium",
            "High"});
            this.cmbUrgency.Location = new System.Drawing.Point(203, 120);
            this.cmbUrgency.Name = "cmbUrgency";
            this.cmbUrgency.Size = new System.Drawing.Size(200, 25);
            this.cmbUrgency.TabIndex = 2;
            // 
            // cmbRisk
            // 
            this.cmbRisk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRisk.FormattingEnabled = true;
            this.cmbRisk.Items.AddRange(new object[] {
            "Low",
            "Medium",
            "High"});
            this.cmbRisk.Location = new System.Drawing.Point(203, 196);
            this.cmbRisk.Name = "cmbRisk";
            this.cmbRisk.Size = new System.Drawing.Size(200, 25);
            this.cmbRisk.TabIndex = 4;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Gainsboro;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.cmbRisk);
            this.panel2.Controls.Add(this.cmbUrgency);
            this.panel2.Controls.Add(this.txtImportance);
            this.panel2.Controls.Add(this.txtCost);
            this.panel2.Controls.Add(this.txtBudget);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(73, 95);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(539, 249);
            this.panel2.TabIndex = 12;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(22, 13);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(165, 21);
            this.label7.TabIndex = 12;
            this.label7.Text = "INPUT PARAMETERS";
            // 
            // btnEvaluate
            // 
            this.btnEvaluate.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnEvaluate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEvaluate.ForeColor = System.Drawing.Color.White;
            this.btnEvaluate.Location = new System.Drawing.Point(136, 350);
            this.btnEvaluate.Name = "btnEvaluate";
            this.btnEvaluate.Size = new System.Drawing.Size(178, 49);
            this.btnEvaluate.TabIndex = 13;
            this.btnEvaluate.Text = "Evaluate Decision:";
            this.btnEvaluate.UseVisualStyleBackColor = false;
            this.btnEvaluate.Click += new System.EventHandler(this.btnEvaluate_Click);
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnReset.Location = new System.Drawing.Point(372, 350);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(178, 49);
            this.btnReset.TabIndex = 14;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // evaluationPanel
            // 
            this.evaluationPanel.BackColor = System.Drawing.Color.DarkSlateGray;
            this.evaluationPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.evaluationPanel.Controls.Add(this.lblExplanationResult);
            this.evaluationPanel.Controls.Add(this.label17);
            this.evaluationPanel.Controls.Add(this.lblDecisionResult);
            this.evaluationPanel.Controls.Add(this.lblPriorityResult);
            this.evaluationPanel.Controls.Add(this.lblRiskResult);
            this.evaluationPanel.Controls.Add(this.lblAffordabilityResult);
            this.evaluationPanel.Controls.Add(this.label11);
            this.evaluationPanel.Controls.Add(this.label12);
            this.evaluationPanel.Controls.Add(this.label10);
            this.evaluationPanel.Controls.Add(this.label9);
            this.evaluationPanel.Controls.Add(this.label8);
            this.evaluationPanel.Location = new System.Drawing.Point(73, 421);
            this.evaluationPanel.Name = "evaluationPanel";
            this.evaluationPanel.Size = new System.Drawing.Size(545, 262);
            this.evaluationPanel.TabIndex = 15;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(23, 16);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(178, 21);
            this.label8.TabIndex = 13;
            this.label8.Text = "EVALUATION RESULTS";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(34, 50);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(95, 17);
            this.label9.TabIndex = 14;
            this.label9.Text = "Affordablility:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(34, 87);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(106, 17);
            this.label10.TabIndex = 15;
            this.label10.Text = "Risk Evaluation:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(271, 87);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(99, 17);
            this.label11.TabIndex = 17;
            this.label11.Text = "Final Decision:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(271, 49);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(95, 17);
            this.label12.TabIndex = 16;
            this.label12.Text = "Priority Score:";
            // 
            // lblAffordabilityResult
            // 
            this.lblAffordabilityResult.AutoSize = true;
            this.lblAffordabilityResult.ForeColor = System.Drawing.Color.White;
            this.lblAffordabilityResult.Location = new System.Drawing.Point(143, 50);
            this.lblAffordabilityResult.Name = "lblAffordabilityResult";
            this.lblAffordabilityResult.Size = new System.Drawing.Size(49, 17);
            this.lblAffordabilityResult.TabIndex = 18;
            this.lblAffordabilityResult.Text = "afford*";
            // 
            // lblRiskResult
            // 
            this.lblRiskResult.AutoSize = true;
            this.lblRiskResult.ForeColor = System.Drawing.Color.White;
            this.lblRiskResult.Location = new System.Drawing.Point(143, 87);
            this.lblRiskResult.Name = "lblRiskResult";
            this.lblRiskResult.Size = new System.Drawing.Size(33, 17);
            this.lblRiskResult.TabIndex = 19;
            this.lblRiskResult.Text = "risk*";
            // 
            // lblPriorityResult
            // 
            this.lblPriorityResult.AutoSize = true;
            this.lblPriorityResult.ForeColor = System.Drawing.Color.White;
            this.lblPriorityResult.Location = new System.Drawing.Point(375, 49);
            this.lblPriorityResult.Name = "lblPriorityResult";
            this.lblPriorityResult.Size = new System.Drawing.Size(55, 17);
            this.lblPriorityResult.TabIndex = 20;
            this.lblPriorityResult.Text = "priority*";
            // 
            // lblDecisionResult
            // 
            this.lblDecisionResult.AutoSize = true;
            this.lblDecisionResult.ForeColor = System.Drawing.Color.White;
            this.lblDecisionResult.Location = new System.Drawing.Point(375, 87);
            this.lblDecisionResult.Name = "lblDecisionResult";
            this.lblDecisionResult.Size = new System.Drawing.Size(61, 17);
            this.lblDecisionResult.TabIndex = 21;
            this.lblDecisionResult.Text = "decision*";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.White;
            this.label17.Location = new System.Drawing.Point(23, 119);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(85, 17);
            this.label17.TabIndex = 22;
            this.label17.Text = "Explanation:";
            // 
            // lblExplanationResult
            // 
            this.lblExplanationResult.BackColor = System.Drawing.Color.DarkSlateGray;
            this.lblExplanationResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblExplanationResult.ForeColor = System.Drawing.Color.White;
            this.lblExplanationResult.Location = new System.Drawing.Point(25, 139);
            this.lblExplanationResult.Name = "lblExplanationResult";
            this.lblExplanationResult.Size = new System.Drawing.Size(497, 103);
            this.lblExplanationResult.TabIndex = 24;
            this.lblExplanationResult.Text = "";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 711);
            this.Controls.Add(this.evaluationPanel);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnEvaluate);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(700, 750);
            this.MinimumSize = new System.Drawing.Size(700, 750);
            this.Name = "Form1";
            this.Text = "Life Decision Support System";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.evaluationPanel.ResumeLayout(false);
            this.evaluationPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtBudget;
        private System.Windows.Forms.TextBox txtCost;
        private System.Windows.Forms.TextBox txtImportance;
        private System.Windows.Forms.ComboBox cmbUrgency;
        private System.Windows.Forms.ComboBox cmbRisk;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnEvaluate;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Panel evaluationPanel;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblAffordabilityResult;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label lblDecisionResult;
        private System.Windows.Forms.Label lblPriorityResult;
        private System.Windows.Forms.Label lblRiskResult;
        private System.Windows.Forms.RichTextBox lblExplanationResult;
    }
}

