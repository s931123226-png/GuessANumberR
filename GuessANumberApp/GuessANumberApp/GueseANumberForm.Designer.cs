namespace GuessANumberApp
{
    partial class GueseANumberForm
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
            this.lblMsgEnter = new System.Windows.Forms.Label();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.lblMsgLog = new System.Windows.Forms.Label();
            this.rtxtLog = new System.Windows.Forms.RichTextBox();
            this.btnCheck = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblMsgEnter
            // 
            this.lblMsgEnter.AutoSize = true;
            this.lblMsgEnter.Location = new System.Drawing.Point(138, 75);
            this.lblMsgEnter.Name = "lblMsgEnter";
            this.lblMsgEnter.Size = new System.Drawing.Size(141, 13);
            this.lblMsgEnter.TabIndex = 0;
            this.lblMsgEnter.Text = "Enter a number between 0-9";
            this.lblMsgEnter.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // txtInput
            // 
            this.txtInput.Location = new System.Drawing.Point(141, 124);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(100, 20);
            this.txtInput.TabIndex = 1;
            // 
            // lblMsgLog
            // 
            this.lblMsgLog.AutoSize = true;
            this.lblMsgLog.Location = new System.Drawing.Point(141, 204);
            this.lblMsgLog.Name = "lblMsgLog";
            this.lblMsgLog.Size = new System.Drawing.Size(24, 13);
            this.lblMsgLog.TabIndex = 4;
            this.lblMsgLog.Text = "test";
            // 
            // rtxtLog
            // 
            this.rtxtLog.Location = new System.Drawing.Point(380, 72);
            this.rtxtLog.Name = "rtxtLog";
            this.rtxtLog.Size = new System.Drawing.Size(125, 142);
            this.rtxtLog.TabIndex = 5;
            this.rtxtLog.Text = "";
            // 
            // btnCheck
            // 
            this.btnCheck.Location = new System.Drawing.Point(272, 124);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(75, 23);
            this.btnCheck.TabIndex = 6;
            this.btnCheck.Text = "Check";
            this.btnCheck.UseVisualStyleBackColor = true;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // GueseANumberForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.rtxtLog);
            this.Controls.Add(this.lblMsgLog);
            this.Controls.Add(this.txtInput);
            this.Controls.Add(this.lblMsgEnter);
            this.Name = "GueseANumberForm";
            this.Text = "Guess A number";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMsgEnter;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Label lblMsgLog;
        private System.Windows.Forms.RichTextBox rtxtLog;
        private System.Windows.Forms.Button btnCheck;
    }
}

