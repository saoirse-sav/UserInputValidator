Public Class Form1
    Private Sub btnInput_Click(sender As Object, e As EventArgs) Handles btnInput.Click

        Dim age As Integer


        Try
            age = Integer.Parse(txtInput.Text)

            If age < 0 Then
                    lblResult.Text = "Age cannot be negative."
                Else
                    lblResult.Text = "Your age is: " & age.ToString()
                End If

            Catch ex As FormatException
                lblResult.Text = "Please enter a valid number."
            End Try
        End Sub
    End Class
