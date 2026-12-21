namespace MiracleList_BD_WinForms.Desktop;

partial class MainForm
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
  if (disposing)
  {
   timer?.Dispose();
   ServiceProvider?.Dispose();
   if (components != null)
   {
    components.Dispose();
   }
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
  components = new System.ComponentModel.Container();
  C_WebView = new Microsoft.AspNetCore.Components.WebView.WindowsForms.BlazorWebView();
  C_StatusPanel = new System.Windows.Forms.Panel();
  C_Status = new System.Windows.Forms.Label();
  C_About = new System.Windows.Forms.Button();
  C_ToolTip = new System.Windows.Forms.ToolTip(components);
  C_StatusPanel.SuspendLayout();
  SuspendLayout();
  //
  // C_WebView
  //
  C_WebView.Dock = System.Windows.Forms.DockStyle.Fill;
  C_WebView.Location = new System.Drawing.Point(0, 0);
  C_WebView.Name = "C_WebView";
  C_WebView.Size = new System.Drawing.Size(1304, 685);
  C_WebView.TabIndex = 0;
  //
  // C_StatusPanel
  //
  C_StatusPanel.BackColor = System.Drawing.Color.FromArgb(52, 122, 182);
  C_StatusPanel.Controls.Add(C_Status);
  C_StatusPanel.Controls.Add(C_About);
  C_StatusPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
  C_StatusPanel.Location = new System.Drawing.Point(0, 685);
  C_StatusPanel.Name = "C_StatusPanel";
  C_StatusPanel.Padding = new System.Windows.Forms.Padding(4);
  C_StatusPanel.Size = new System.Drawing.Size(1304, 36);
  C_StatusPanel.TabIndex = 1;
  //
  // C_Status
  //
  C_Status.AutoEllipsis = true;
  C_Status.Dock = System.Windows.Forms.DockStyle.Fill;
  C_Status.ForeColor = System.Drawing.Color.White;
  C_Status.Location = new System.Drawing.Point(4, 4);
  C_Status.Name = "C_Status";
  C_Status.Size = new System.Drawing.Size(1116, 28);
  C_Status.TabIndex = 0;
  C_Status.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
  //
  // C_About
  //
  C_About.AutoSize = true;
  C_About.BackColor = System.Drawing.SystemColors.Control;
  C_About.Dock = System.Windows.Forms.DockStyle.Right;
  C_About.Location = new System.Drawing.Point(1120, 4);
  C_About.Name = "C_About";
  C_About.Size = new System.Drawing.Size(180, 28);
  C_About.TabIndex = 1;
  C_About.Text = "About the WinForms Host App";
  C_About.UseVisualStyleBackColor = false;
  C_About.Click += C_About_Click;
  //
  // MainForm
  //
  AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
  AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
  ClientSize = new System.Drawing.Size(1304, 721);
  Controls.Add(C_WebView);
  Controls.Add(C_StatusPanel);
  Name = "MainForm";
  StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
  Text = "MiracleList Blazor Desktop (Windows Forms)";
  C_StatusPanel.ResumeLayout(false);
  C_StatusPanel.PerformLayout();
  ResumeLayout(false);
 }

 #endregion

 private Microsoft.AspNetCore.Components.WebView.WindowsForms.BlazorWebView C_WebView;
 private System.Windows.Forms.Panel C_StatusPanel;
 private System.Windows.Forms.Label C_Status;
 private System.Windows.Forms.Button C_About;
 private System.Windows.Forms.ToolTip C_ToolTip;
}
