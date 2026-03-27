Public Class Form1
    Dim tiem As Boolean = False
    Dim crono As Integer = 0
    Dim minu As Integer = 0
    Dim segs As Integer = 0
    Dim mili As Integer = 0
    Private Sub acti_Click(sender As Object, e As EventArgs) Handles acti.Click
        If tiem = False Then
            Timer1.Enabled = True
            acti.Text = "Stop"
            tiem = True
        ElseIf tiem = True Then
            Timer1.Enabled = False
            acti.Text = "Start"
            tiem = False
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        crono = crono + 1
        mili = crono Mod 100
        segs = (crono \ 100) Mod 60
        minu = crono \ 6000



        tuno.Text = minu.ToString("00") & " : " & segs.ToString("00") & " : " & mili.ToString("00")

    End Sub

    Private Sub rese_Click(sender As Object, e As EventArgs) Handles rese.Click
        crono = 0
        Timer1.Enabled = False
        tuno.Text = 0


        tiem = False
        acti.Text = "Start"

    End Sub
End Class
