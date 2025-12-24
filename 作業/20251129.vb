Imports System

Module Program
    Sub Main(args As String())
        Console.WriteLine("Hello World!")
    End Sub
End Module
Namespace Total_Sales
{
    Partial Class Form1
    {
        /// <summary>
        /// 必要的設計工具變數。
        /// </summary>
        Private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        Protected override void Dispose(bool disposing)
        {
            If (disposing && (components!= null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        Private void InitializeComponent()
        {
            this.outputDescriptionLabel = New System.Windows.Forms.Label();
            this.totalLabel = New System.Windows.Forms.Label();
            this.calculateButton = New System.Windows.Forms.Button();
            this.exitButton = New System.Windows.Forms.Button();
            this.salesListBox = New System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // outputDescriptionLabel
            // 
            this.outputDescriptionLabel.AutoSize = true;
            this.outputDescriptionLabel.Font = New System.Drawing.Font("微軟正黑體", 18F);
            this.outputDescriptionLabel.Location = New System.Drawing.Point(25, 30);
            this.outputDescriptionLabel.Name = "outputDescriptionLabel";
            this.outputDescriptionLabel.Size = New System.Drawing.Size(155, 30);
            this.outputDescriptionLabel.TabIndex = 0;
            this.outputDescriptionLabel.Text = "總銷售額：";
            // 
            // totalLabel
            // 
            this.totalLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.totalLabel.Font = New System.Drawing.Font("微軟正黑體", 18F);
            this.totalLabel.Location = New System.Drawing.Point(190, 25);
            this.totalLabel.Name = "totalLabel";
            this.totalLabel.Size = New System.Drawing.Size(180, 40);
            this.totalLabel.TabIndex = 1;
            this.totalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // calculateButton
            // 
            this.calculateButton.Font = New System.Drawing.Font("微軟正黑體", 18F);
            this.calculateButton.Location = New System.Drawing.Point(25, 330);
            this.calculateButton.Name = "calculateButton";
            this.calculateButton.Size = New System.Drawing.Size(165, 80);
            this.calculateButton.TabIndex = 2;
            this.calculateButton.Text = "讀取銷售數據並計算總額";
            this.calculateButton.UseVisualStyleBackColor = true;
            this.calculateButton.Click += New System.EventHandler(this.calculateButton_Click);
            // 
            // exitButton
            // 
            this.exitButton.Font = New System.Drawing.Font("微軟正黑體", 18F);
            this.exitButton.Location = New System.Drawing.Point(205, 330);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = New System.Drawing.Size(165, 80);
            this.exitButton.TabIndex = 3;
            this.exitButton.Text = "退出";
            this.exitButton.UseVisualStyleBackColor = true;
            this.exitButton.Click += New System.EventHandler(this.exitButton_Click);
            // 
            // salesListBox
            // 
            this.salesListBox.Font = New System.Drawing.Font("微軟正黑體", 18F);
            this.salesListBox.FormattingEnabled = true;
            this.salesListBox.ItemHeight = 30;
            this.salesListBox.Location = New System.Drawing.Point(25, 85);
            this.salesListBox.Name = "salesListBox";
            this.salesListBox.Size = New System.Drawing.Size(345, 214);
            this.salesListBox.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = New System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = New System.Drawing.Size(400, 435);
            this.Controls.Add(this.salesListBox);
            this.Controls.Add(this.exitButton);
            this.Controls.Add(this.calculateButton);
            this.Controls.Add(this.totalLabel);
            this.Controls.Add(this.outputDescriptionLabel);
            this.Name = "Form1";
            this.Text = "總銷售額";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        Private System.Windows.Forms.Label outputDescriptionLabel;   // 顯示「總銷售額：」的標籤
        Private System.Windows.Forms.Label totalLabel;               // 顯示總銷售額數值的標籤
        Private System.Windows.Forms.Button calculateButton;         // 讀取銷售數據並計算總額的按鈕
        Private System.Windows.Forms.Button exitButton;              // 退出程式的按鈕
        Private System.Windows.Forms.ListBox salesListBox;           // 顯示檔案中讀取到的銷售資料
    }
}
