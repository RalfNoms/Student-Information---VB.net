Imports MySql.Data.MySqlClient
Imports System.IO
Imports System.Drawing.Imaging
Public Class main

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CenterToScreen()
        Timer1.Enabled = True
        Timer2.Enabled = True
        connect_db()
        ds = New DataSet
        da = New MySqlDataAdapter("select * from student_records", sqlcon)
        da.Fill(ds, "student_records")
        DataGridView1.DataSource = ds.Tables("student_records")
        disconnect_db()
    End Sub

    Private Sub btn_insert_Click(sender As Object, e As EventArgs) Handles btn_insert.Click
        connect_db()
        ds = New DataSet
        da = New MySqlDataAdapter("insert into student_records(firstname,lastname,age,gender,address,course) values (@firstname,@lastname,@age,@gender,@address,@course)", sqlcon)
        da.SelectCommand.Parameters.AddWithValue("@firstname", txt_firstname.Text)
        da.SelectCommand.Parameters.AddWithValue("@lastname", txt_lastname.Text)
        da.SelectCommand.Parameters.AddWithValue("@age", txt_age.Text)
        da.SelectCommand.Parameters.AddWithValue("@gender", txt_gender.Text)
        da.SelectCommand.Parameters.AddWithValue("@address", txt_address.Text)
        da.SelectCommand.Parameters.AddWithValue("@course", txt_course.Text)
        da.Fill(ds, "student_records")
        MsgBox("added successfully")
        disconnect_db()

        connect_db()
        ds = New DataSet
        da = New MySqlDataAdapter("select * from student_records", sqlcon)
        da.Fill(ds, "student_records")
        DataGridView1.DataSource = ds.Tables("student_records")
        disconnect_db()
    End Sub

    Private Sub btn_clear_Click(sender As Object, e As EventArgs) Handles btn_clear.Click
        lbl_idnumber.Text = ""
        txt_firstname.Text = ""
        txt_lastname.Text = ""
        txt_age.Text = ""
        txt_gender.Text = ""
        txt_address.Text = ""
        txt_course.Text = ""
        txt_search.Text = ""
        PictureBox1.Image = Nothing


    End Sub


    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        lbl_idnumber.Text = DataGridView1.SelectedRows(0).Cells("idnumber").Value.ToString()
        txt_firstname.Text = DataGridView1.SelectedRows(0).Cells("firstname").Value.ToString()
        txt_lastname.Text = DataGridView1.SelectedRows(0).Cells("lastname").Value.ToString()
        txt_age.Text = DataGridView1.SelectedRows(0).Cells("age").Value.ToString()
        txt_gender.Text = DataGridView1.SelectedRows(0).Cells("gender").Value.ToString()
        txt_address.Text = DataGridView1.SelectedRows(0).Cells("address").Value.ToString()
        txt_course.Text = DataGridView1.SelectedRows(0).Cells("course").Value.ToString()

    End Sub

    Private Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click
        connect_db()
        ds = New DataSet
        da = New MySqlDataAdapter("update student_records set firstname=@firstname,lastname=@lastname,age=@age,gender=@gender,address=@address,course=@course where idnumber=@idnumber", sqlcon)
        da.SelectCommand.Parameters.AddWithValue("@idnumber", lbl_idnumber.Text)
        da.SelectCommand.Parameters.AddWithValue("@firstname", txt_firstname.Text)
        da.SelectCommand.Parameters.AddWithValue("@lastname", txt_lastname.Text)
        da.SelectCommand.Parameters.AddWithValue("@age", txt_age.Text)
        da.SelectCommand.Parameters.AddWithValue("@gender", txt_gender.Text)
        da.SelectCommand.Parameters.AddWithValue("@address", txt_address.Text)
        da.SelectCommand.Parameters.AddWithValue("@course", txt_course.Text)
        da.Fill(ds, "student_records")
        disconnect_db()

        MsgBox("Updated Successfully")

        connect_db()
        ds = New DataSet
        da = New MySqlDataAdapter("select * from student_records", sqlcon)
        da.Fill(ds, "student_records")
        DataGridView1.DataSource = ds.Tables("student_records")
        disconnect_db()
    End Sub

    Private Sub btn_remove_Click(sender As Object, e As EventArgs) Handles btn_remove.Click
        connect_db()
        ds = New DataSet
        da = New MySqlDataAdapter("Delete from student_records where idnumber=@idnumber", sqlcon)
        da.SelectCommand.Parameters.AddWithValue("idnumber", lbl_idnumber.Text)
        da.Fill(ds, "student_records")
        MsgBox("The data has been Deleted")
        disconnect_db()

        connect_db()
        ds = New DataSet
        da = New MySqlDataAdapter("select * from student_records", sqlcon)
        da.Fill(ds, "student_records")
        DataGridView1.DataSource = ds.Tables("student_records")
        disconnect_db()
    End Sub

    Private Sub txt_search_TextChanged(sender As Object, e As EventArgs) Handles txt_search.TextChanged
        ds = New DataSet
        da = New MySqlDataAdapter("select * from student_records where idnumber like '%" & txt_search.Text & "' or firstname like '" & txt_search.Text & "%' or lastname like '" & txt_search.Text & "%'", sqlcon)
        da.Fill(ds, "student_records")
        DataGridView1.DataSource = ds.Tables("student_records").DefaultView

    End Sub

    Private Sub btn_print_Click(sender As Object, e As EventArgs) Handles btn_print.Click
        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.WindowState = FormWindowState.Maximized
        PrintPreviewDialog1.ShowDialog()

    End Sub
   
    Private Sub PrintDocument1_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim imagebmp As New Bitmap(Me.DataGridView1.Width, Me.DataGridView1.Height)
        DataGridView1.DrawToBitmap(imagebmp, New Rectangle(30, 30, Me.DataGridView1.Width, Me.DataGridView1.Height))
        e.Graphics.DrawImage(imagebmp, 30, 0)

    End Sub

    Private Sub btn_admin_Click(sender As Object, e As EventArgs) Handles btn_admin.Click
        user_log.Show()
    End Sub

    Private Sub btn_image_Click(sender As Object, e As EventArgs) Handles btn_image.Click
        Dim opf As New OpenFileDialog
        opf.Filter = "Choose Image(*.jpg;*.png;*.gif)|*.jpg;*.png;*.gif"
        If opf.ShowDialog = Windows.Forms.DialogResult.OK Then
            PictureBox1.Image = Image.FromFile(opf.FileName)

        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        lbl_date.Text = Date.Now.ToString("mm-dd-yyyy")
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        lbl_time.Text = Date.Now.ToString("hh:mm:ss")
    End Sub
End Class
