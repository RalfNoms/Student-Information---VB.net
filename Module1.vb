Imports MySql.Data.MySqlClient

Module Module1

    Public sqlcon As New MySqlConnection
    Public ds As DataSet
    Public da As New MySqlDataAdapter

    Public Sub connect_db()
        If sqlcon.State = ConnectionState.Closed Then
            sqlcon = New MySqlConnection("server=localhost;userid=root;password=;database=student_db")
            sqlcon.Open()
        End If
    End Sub

    Public Sub disconnect_db()
        If sqlcon.State = ConnectionState.Open Then
            sqlcon.Close()
        End If
    End Sub


End Module
