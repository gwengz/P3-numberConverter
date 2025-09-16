Public Class Form1

    Private Sub btnConvert_Click(sender As Object, e As EventArgs) Handles btnConvert.Click
        Dim input As String = txtInput.Text.Trim().ToLower()
        Dim number As Integer = -1

        Select Case input
            'USER CAN ONLY ENTER 0-20.
            Case "zero" : number = 0
            Case "one" : number = 1
            Case "two" : number = 2
            Case "three" : number = 3
            Case "four" : number = 4
            Case "five" : number = 5
            Case "six" : number = 6
            Case "seven" : number = 7
            Case "eight" : number = 8
            Case "nine" : number = 9
            Case "ten" : number = 10
            Case "eleven" : number = 11
            Case "twelve" : number = 12
            Case "thirteen" : number = 13
            Case "fourteen" : number = 14
            Case "fifteen" : number = 15
            Case "sixteen" : number = 16
            Case "seventeen" : number = 17
            Case "eighteen" : number = 18
            Case "nineteen" : number = 19
            Case "twenty" : number = 20
            Case Else
                number = -1
        End Select

        If number <> -1 Then
            lblResult.Text = "Converted number: " & number.ToString()
        Else
            lblResult.Text = "Invalid input. Please enter a number word (e.g., one, two, ten)."
        End If
    End Sub

End Class
