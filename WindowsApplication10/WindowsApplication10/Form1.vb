Public Class Form1
    Dim a As String
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox1.Text = "Qusai "
        TextBox2.Text = "Ahmed "
        TextBox3.Text = "Saleh"
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        a = TextBox2.Text
        Dim middle As String
        middle = a.Substring(0, 6)
        TextBox4.Text = middle
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        a = TextBox1.Text & TextBox2.Text & TextBox3.Text
        Dim x As String
        x = a.Remove(6, 5)
        TextBox4.Text = x

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        a = TextBox1.Text & TextBox2.Text & TextBox3.Text
        Dim newstr As String
        newstr = a.Insert(0, "Ahmed ")
        TextBox4.Text = newstr

    End Sub
End Class
