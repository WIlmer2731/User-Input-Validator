Public Class Form1

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        lblResult.Text = ""

        Try
            Dim age As Integer = Integer.Parse(txtAge.Text)

            If age < 0 Then

                Throw New NegativeAgeException("Age cannot be negative.")
            End If

            lblResult.Text = $"Your age is {age}."
        Catch ex As FormatException
            lblResult.Text = "Please enter a valid number."
        Catch ex As NegativeAgeException
            lblResult.Text = ex.Message
        Catch ex As Exception

            lblResult.Text = $"Unexpected error: {ex.Message}"
        End Try

    End Sub

End Class


Public Class NegativeAgeException
    Inherits Exception

    Public Sub New(message As String)
        MyBase.New(message)
    End Sub
End Class
