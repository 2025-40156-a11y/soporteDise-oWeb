Public Class Form1


    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If ProgressBar.Value <= 100  Then Then
        ProgressBar.Value = ProgressBar.Value + 1%()
    End Sub

    
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        Label1.Text = "sistema cargando" & ProgressBar.Value & "&"
        else 
        Timer1.Enabled = False
        Me.Hide()
        Form.Show()


    End Sub

    Private Sub GuardarToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GuardarToolStripMenuItem.Click
        If MsgBox.text = ("datos guardados"()) Then


    End Sub

    Private Sub TrabajadoresToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TrabajadoresToolStripMenuItem.Click
        If DataGridView.form2() Then

    End Sub

    Private Sub ClientesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClientesToolStripMenuItem.Click
        If DataGridView.botton " ingrese datos"()

    End Sub
End Class
