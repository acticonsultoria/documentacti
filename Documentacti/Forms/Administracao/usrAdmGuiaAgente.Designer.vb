<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class usrAdmGuiaAgente
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Me.wbGuia = New System.Windows.Forms.WebBrowser()
        Me.SuspendLayout()
        '
        'wbGuia
        '
        Me.wbGuia.AllowWebBrowserDrop = False
        Me.wbGuia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.wbGuia.IsWebBrowserContextMenuEnabled = False
        Me.wbGuia.Location = New System.Drawing.Point(0, 0)
        Me.wbGuia.MinimumSize = New System.Drawing.Size(20, 20)
        Me.wbGuia.Name = "wbGuia"
        Me.wbGuia.ScriptErrorsSuppressed = True
        Me.wbGuia.Size = New System.Drawing.Size(1200, 565)
        Me.wbGuia.TabIndex = 0
        Me.wbGuia.WebBrowserShortcutsEnabled = False
        '
        'usrAdmGuiaAgente
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 14.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Transparent
        Me.Controls.Add(Me.wbGuia)
        Me.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "usrAdmGuiaAgente"
        Me.Size = New System.Drawing.Size(1200, 565)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents wbGuia As System.Windows.Forms.WebBrowser

End Class
