<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtemail = New System.Windows.Forms.TextBox()
        Me.txtpassword = New System.Windows.Forms.TextBox()
        Me.chkremember = New System.Windows.Forms.CheckBox()
        Me.btnlogin = New System.Windows.Forms.Button()
        Me.btncreateacc = New System.Windows.Forms.Button()
        Me.lblforgotpass = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(287, 190)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(59, 22)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Email"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(287, 279)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(97, 22)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Password"
        '
        'txtemail
        '
        Me.txtemail.Location = New System.Drawing.Point(291, 215)
        Me.txtemail.Multiline = True
        Me.txtemail.Name = "txtemail"
        Me.txtemail.Size = New System.Drawing.Size(305, 47)
        Me.txtemail.TabIndex = 2
        '
        'txtpassword
        '
        Me.txtpassword.Location = New System.Drawing.Point(291, 304)
        Me.txtpassword.Multiline = True
        Me.txtpassword.Name = "txtpassword"
        Me.txtpassword.Size = New System.Drawing.Size(305, 47)
        Me.txtpassword.TabIndex = 3
        '
        'chkremember
        '
        Me.chkremember.AutoSize = True
        Me.chkremember.BackColor = System.Drawing.Color.Transparent
        Me.chkremember.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkremember.ForeColor = System.Drawing.SystemColors.ControlLight
        Me.chkremember.Location = New System.Drawing.Point(291, 357)
        Me.chkremember.Name = "chkremember"
        Me.chkremember.Size = New System.Drawing.Size(130, 20)
        Me.chkremember.TabIndex = 4
        Me.chkremember.Text = "Remember me"
        Me.chkremember.UseVisualStyleBackColor = False
        '
        'btnlogin
        '
        Me.btnlogin.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.btnlogin.BackgroundImage = Global.PET_ADOPTION_SYSTEM.My.Resources.Resources.Button_Color
        Me.btnlogin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnlogin.FlatAppearance.BorderSize = 0
        Me.btnlogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnlogin.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnlogin.ForeColor = System.Drawing.Color.White
        Me.btnlogin.Location = New System.Drawing.Point(291, 401)
        Me.btnlogin.Name = "btnlogin"
        Me.btnlogin.Size = New System.Drawing.Size(305, 31)
        Me.btnlogin.TabIndex = 5
        Me.btnlogin.Text = "Log In"
        Me.btnlogin.UseVisualStyleBackColor = False
        '
        'btncreateacc
        '
        Me.btncreateacc.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.btncreateacc.BackgroundImage = Global.PET_ADOPTION_SYSTEM.My.Resources.Resources.Button_Color
        Me.btncreateacc.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btncreateacc.FlatAppearance.BorderSize = 0
        Me.btncreateacc.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btncreateacc.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btncreateacc.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.btncreateacc.Location = New System.Drawing.Point(291, 441)
        Me.btncreateacc.Name = "btncreateacc"
        Me.btncreateacc.Size = New System.Drawing.Size(305, 31)
        Me.btncreateacc.TabIndex = 6
        Me.btncreateacc.Text = "Create A new account"
        Me.btncreateacc.UseVisualStyleBackColor = False
        '
        'lblforgotpass
        '
        Me.lblforgotpass.AutoSize = True
        Me.lblforgotpass.BackColor = System.Drawing.Color.Transparent
        Me.lblforgotpass.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblforgotpass.Location = New System.Drawing.Point(371, 476)
        Me.lblforgotpass.Name = "lblforgotpass"
        Me.lblforgotpass.Size = New System.Drawing.Size(147, 18)
        Me.lblforgotpass.TabIndex = 7
        Me.lblforgotpass.Text = "Forgot Password?"
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.PET_ADOPTION_SYSTEM.My.Resources.Resources.PET_ADOPTION_SYSTEM
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(874, 653)
        Me.Controls.Add(Me.lblforgotpass)
        Me.Controls.Add(Me.btncreateacc)
        Me.Controls.Add(Me.btnlogin)
        Me.Controls.Add(Me.chkremember)
        Me.Controls.Add(Me.txtpassword)
        Me.Controls.Add(Me.txtemail)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form2"
        Me.Text = "Form2"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtemail As TextBox
    Friend WithEvents txtpassword As TextBox
    Friend WithEvents chkremember As CheckBox
    Friend WithEvents btnlogin As Button
    Friend WithEvents btncreateacc As Button
    Friend WithEvents lblforgotpass As Label
End Class
