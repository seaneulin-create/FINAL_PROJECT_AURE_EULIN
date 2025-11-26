Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel
Imports MySql.Data.MySqlClient
Public Class Form3
    Private Sub btncreate_Click(sender As Object, e As EventArgs) Handles btncreate.Click

        Dim conn As New MySqlConnection("server=localhost;userid=root;password=seaneulin;database=users_db")
        Dim Fname As String = txtfullname.Text
        Dim Email As String = txtemail.Text
        Dim pass As String = txtpassword.Text
        Dim Cpassword As String = txtconfirmpass.Text
        Dim Address As String = txtaddress.Text
        Dim CNumber As String = txtphonenum.Text
        Dim DATETIMES As String = DateTimePicker1.Value

        If pass <> Cpassword Then
            MessageBox.Show("Password and Confirm Password doesn't match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        If Fname = "" Or pass = "" Or Cpassword = "" Or Address = "" Or CNumber = "" Or DATETIMES = "" Then
            MessageBox.Show("Please fill all required fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim sql As String = "INSERT INTO tb_users (Fname, Email, pass, Cpassword, Address, CNumber, DATETIMES) VALUES (@fn, @Email, @pass, @Cpassword, @Address, @Cnumber, @dob)"

        Try
            conn.Open()

            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@fn", txtfullname.Text)
                cmd.Parameters.AddWithValue("@Email", txtemail.Text)
                cmd.Parameters.AddWithValue("@pass", txtpassword)
                cmd.Parameters.AddWithValue("@Cpassword", txtconfirmpass.Text)
                cmd.Parameters.AddWithValue("@Address", txtaddress.Text)
                cmd.Parameters.AddWithValue("@Cnumber", txtphonenum.Text)
                cmd.Parameters.AddWithValue("@dob", DateTimePicker1.Value)
                cmd.ExecuteNonQuery()

            End Using

            MessageBox.Show("Account Created.")

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)

        Finally
            conn.Close()
        End Try


        Form2.Show()
        Me.Hide()


    End Sub
    Private Sub btnbacklog_Click(sender As Object, e As EventArgs) Handles btnbacklog.Click
        Form2.Show()
        Me.Hide()
    End Sub

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class