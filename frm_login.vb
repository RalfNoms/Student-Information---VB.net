Imports MySql.Data.MySqlClient
Public Class frm_login

    Private Sub frm_login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CenterToScreen()
    End Sub

   
    Private Sub btn_login_Click(sender As Object, e As EventArgs) Handles btn_login.Click
        connect_db()
        ds = New DataSet
        da = New MySqlDataAdapter("select username,password from user_login where username=@username and password=@password", sqlcon)
        da.SelectCommand.Parameters.AddWithValue("@username", txt_username.Text)
        da.SelectCommand.Parameters.AddWithValue("@password", txt_password.Text)
        da.Fill(ds, "user_login")
        disconnect_db()

        If ds.Tables("user_login").Rows.Count > 0 Then
            MsgBox("Welcome to the main page")
            main.Show()

        Else
            MsgBox("Invalid Input")
        End If
    End Sub

    Private Sub btn_clear_Click(sender As Object, e As EventArgs) Handles btn_clear.Click
        txt_username.Text = ""
        txt_password.Text = ""
    End Sub

    Private Sub btn_register_Click(sender As Object, e As EventArgs) Handles btn_register.Click
        Frm_registervb.Show()
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked Then
            txt_password.UseSystemPasswordChar = False
        Else
            txt_password.UseSystemPasswordChar = True
        End If
    End Sub

    Private Sub btn_exit_Click(sender As Object, e As EventArgs) Handles btn_exit.Click
        Me.Close()
    End Sub
End Class