Imports MySql.Data.MySqlClient


Public Class Form2
    Private chkRememberMe As Object

    Private Sub btncreateacc_Click(sender As Object, e As EventArgs) Handles btncreateacc.Click
        Form3.Show()
        Me.Hide()
    End Sub


    Private Sub btnlogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click

        Dim conn As New MySqlConnection("server=localhost;user=root;password=seaneulin;database=users_db;")
        Dim cmd As New MySqlCommand("SELECT * FROM tb_users WHERE Email=@Email AND Cpassword=@pass", conn)

        cmd.Parameters.AddWithValue("@Email", txtemail.Text)
        cmd.Parameters.AddWithValue("@pass", txtpassword.Text)

        Try
            conn.Open()
            Dim dr As MySqlDataReader = cmd.ExecuteReader()

            If dr.HasRows Then
                MessageBox.Show("Login Successful!")

                ' REMEMBER ME FUNCTION
                If chkremember.Checked Then
                    My.Settings.SavedEmail = txtemail.Text
                    My.Settings.SavedPassword = txtpassword.Text
                    My.Settings.RememberMe = True
                Else
                    My.Settings.SavedEmail = ""
                    My.Settings.SavedPassword = ""
                    My.Settings.RememberMe = False
                End If

                My.Settings.Save()


                My.Settings.Save()

                Form4.Show()
                Me.Hide()

            Else
                MessageBox.Show("Invalid email or password.")
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        Finally
            conn.Close()
        End Try

    End Sub
End Class