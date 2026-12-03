<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.btnNewInspection = New System.Windows.Forms.Button()
        Me.btnOpenInspection = New System.Windows.Forms.Button()
        Me.btnSites = New System.Windows.Forms.Button()
        Me.btnReports = New System.Windows.Forms.Button()
        Me.btnSettings = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(40, 30)
        Me.lblTitle.Text = "Service Inspection Report"
        Me.btnNewInspection.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnNewInspection.Location = New System.Drawing.Point(60, 120)
        Me.btnNewInspection.Size = New System.Drawing.Size(300, 60)
        Me.btnNewInspection.Text = "New Inspection"
        Me.btnOpenInspection.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnOpenInspection.Location = New System.Drawing.Point(60, 200)
        Me.btnOpenInspection.Size = New System.Drawing.Size(300, 60)
        Me.btnOpenInspection.Text = "Open Inspection"
        Me.btnSites.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnSites.Location = New System.Drawing.Point(60, 280)
        Me.btnSites.Size = New System.Drawing.Size(300, 60)
        Me.btnSites.Text = "Sites"
        Me.btnReports.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnReports.Location = New System.Drawing.Point(60, 360)
        Me.btnReports.Size = New System.Drawing.Size(300, 60)
        Me.btnReports.Text = "Reports"
        Me.btnSettings.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnSettings.Location = New System.Drawing.Point(60, 440)
        Me.btnSettings.Size = New System.Drawing.Size(300, 60)
        Me.btnSettings.Text = "Settings"
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1100, 650)
        Me.Controls.Add(Me.btnSettings)
        Me.Controls.Add(Me.btnReports)
        Me.Controls.Add(Me.btnSites)
        Me.Controls.Add(Me.btnOpenInspection)
        Me.Controls.Add(Me.btnNewInspection)
        Me.Controls.Add(Me.lblTitle)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Service Inspection Report - Version 1.6"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents btnNewInspection As System.Windows.Forms.Button
    Friend WithEvents btnOpenInspection As System.Windows.Forms.Button
    Friend WithEvents btnSites As System.Windows.Forms.Button
    Friend WithEvents btnReports As System.Windows.Forms.Button
    Friend WithEvents btnSettings As System.Windows.Forms.Button

End Class