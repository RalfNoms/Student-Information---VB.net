Imports MySql.Data.MySqlClient
Public Class user_log

    Private Sub admin_log_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CenterToScreen()
        connect_db()
        ds = New DataSet
        da = New MySqlDataAdapter("select * from user_login", sqlcon)
        da.Fill(ds, "user_login")
        DataGridView1.DataSource = ds.Tables("user_login")
        disconnect_db()

    End Sub


End Class