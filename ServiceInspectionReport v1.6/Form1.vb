Imports System.Windows.Forms

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Service Inspection Report - Version 1.6"
    End Sub

    Private Sub btnNewInspection_Click(sender As Object, e As EventArgs) Handles btnNewInspection.Click
        Dim reportForm As New Form2()
        reportForm.Show()
    End Sub

    Private Sub btnOpenInspection_Click(sender As Object, e As EventArgs) Handles btnOpenInspection.Click
        MessageBox.Show("Open Inspection will be added in the next version.")
    End Sub

    Private Sub btnSites_Click(sender As Object, e As EventArgs) Handles btnSites.Click
        MessageBox.Show("Sites will be added in the next version.")
    End Sub

    Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click
        MessageBox.Show("Reports will be added in the next version.")
    End Sub

    Private Sub btnSettings_Click(sender As Object, e As EventArgs) Handles btnSettings.Click
        MessageBox.Show("Settings will be added in the next version.")
    End Sub

End Class