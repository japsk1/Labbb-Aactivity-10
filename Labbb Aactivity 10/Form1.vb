Imports System.IO
Imports System.Linq

Public Class Form1

    Dim num As Integer
    Dim numbers As New List(Of Integer)()
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged


    End Sub

    Private Sub Read_Click(sender As Object, e As EventArgs) Handles Read.Click
        num = TextBox1.Text
        ListBox1.Items.Add(num)
        numbers.Add(num)
    End Sub

    Private Sub Sort_Click(sender As Object, e As EventArgs) Handles Sort.Click

        Dim Sorted = numbers.OrderBy(Function(x) x).ToList
        numbers = Sorted
        MessageBox.Show(String.Join(", ", Sorted), " Sorted numbers ")

    End Sub

    Private Sub Write_Click(sender As Object, e As EventArgs) Handles Write.Click

        Try
            num = CInt(TextBox1.Text)
            Dim filepath As String = "Sample.txt"
            Using writer As New StreamWriter(filepath)
                writer.WriteLine(num)
            End Using

            MessageBox.Show("Data Written sucessully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
End Class
