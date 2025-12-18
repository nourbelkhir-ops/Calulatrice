Public Class Form1
    Dim a As Integer
    Dim b As Integer
    Dim s As Integer
    Dim ch As String = ""
    Dim test As Boolean = False

    Private Sub btn_plus_Click(sender As Object, e As EventArgs) Handles btn_plus.Click
        a = Val(txta.Text)
        b = Val(txtb.Text)
        s = a + b
        ch = txta.Text & " + " & txtb.Text & " = " & s
        test = True

    End Sub

    Private Sub btn_moins_Click(sender As Object, e As EventArgs) Handles btn_moins.Click
        a = Val(txta.Text)
        b = Val(txtb.Text)
        s = a - b
        ch = txta.Text & " - " & txtb.Text & " = " & s
        test = True

    End Sub

    Private Sub btn_egal_Click(sender As Object, e As EventArgs) Handles btn_egal.Click
        If txta.Text = "" Or txtb.Text = "" Then
            MessageBox.Show("veuiller introduire les valeurs de a et b", "ERREUR")
            test = False
        End If
        If test Then
            lblres.Text = ch
        End If

    End Sub

    Private Sub btn_reset_Click(sender As Object, e As EventArgs) Handles btn_reset.Click
        txta.Text = ""
        txtb.Text = ""
        lblres.Text = ""
        test = False


    End Sub


End Class
