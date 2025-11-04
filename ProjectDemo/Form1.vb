Imports System.ComponentModel
Imports System.IO
Imports System.Linq.Expressions

Public Class Form1

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnWrite.Click
        Try
            Dim filePath As String = "Sample.txt" 'File location


            Using writer As New StreamWriter(filePath, True) 'True to append
                writer.WriteLine("Hello this is a test file")
                writer.WriteLine("Second line of text")


            End Using
            MessageBox.Show("Data Wrtiten Successfully", "Success")
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Try
    End Sub
End Class
