Public Class Form1
    Private Sub Number_Click(sender As Object, e As EventArgs) Handles btn1.Click, btn2.Click, btn3.Click, btn4.Click, btn5.Click, btn6.Click, btn7.Click, btn8.Click, btn9.Click
        Dim ButtonValue As Button = CType(sender, Button)

        ' If the only thing there is a 0, replace it instead of adding to it
        If txtbxresult.Text = "0" Then
            txtbxresult.Text = ButtonValue.Text
        Else
            txtbxresult.Text &= ButtonValue.Text
        End If
    End Sub

    Private Sub btn0_Zero(sender As Object, e As EventArgs) Handles btn0.Click
        ' Only add a 0 if the box isn't already just "0"
        If txtbxresult.Text <> "0" Then
            txtbxresult.Text &= "0"
        End If
    End Sub

    Private Sub btndot_Decimal(sender As Object, e As EventArgs) Handles btndecimal.Click
        If txtbxresult.Text = String.Empty Then
            txtbxresult.Text &= "0."
        ElseIf Not txtbxresult.Text.Contains(".") Then
            txtbxresult.Text &= "."

        End If
    End Sub

    Private Sub btnClear_Clear(sender As Object, e As EventArgs) Handles btnClear.Click
        txtbxresult.Text = String.Empty
    End Sub

    Private Sub operators(sender As Object, e As EventArgs) Handles btnadd.Click,
    btnsub.Click, btnmul.Click, btndiv.Click
        txtbxresult.Text &= CType(sender, Button).Text
    End Sub

    Private Sub Equalslick(sender As Object, e As EventArgs) Handles btnequal.Click
        Try
            Dim expression As String = txtbxresult.Text
            Dim result As Object
            Dim table As New DataTable
            result = table.Compute(expression, String.Empty)
            txtbxresult.Text = result.ToString
        Catch ex As Exception
            txtbxresult.Text = "Error in Expression"
        End Try

    End Sub



    Private Sub btnpercent_Click(sender As Object, e As EventArgs) Handles btnpercent.Click
        Dim value As Double = Double.Parse(txtbxresult.Text)
        txtbxresult.Text = (value / 100).ToString()
    End Sub

    Private Sub btnback_Click(sender As Object, e As EventArgs) Handles btnback.Click
        If txtbxresult.Text.Length > 0 Then
            ' You must set the Text property to the new shorter string
            txtbxresult.Text = txtbxresult.Text.Substring(0, txtbxresult.Text.Length - 1)
        End If
    End Sub
End Class
