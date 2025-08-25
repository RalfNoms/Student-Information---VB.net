Imports MySql.Data.MySqlClient

Public Class Frm_registervb

    Private Sub Frm_registervb_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CenterToScreen()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub btn_register_Click(sender As Object, e As EventArgs) Handles btn_register.Click
        connect_db()
        ds = New DataSet
        da = New MySqlDataAdapter("insert into user_login(firstname,lastname,username,password) values (@firstname,@lastname,@username,@password)", sqlcon)
        da.SelectCommand.Parameters.AddWithValue("@firstname", txt_firstname.Text)
        da.SelectCommand.Parameters.AddWithValue("@lastname", txt_lastname.Text)
        da.SelectCommand.Parameters.AddWithValue("@username", txt_username.Text)
        da.SelectCommand.Parameters.AddWithValue("@password", txt_password.Text)
        da.Fill(ds, "user_login")
        MsgBox("You have been Registered")
        disconnect_db()



    End Sub
End Class