Imports System.IO
Imports System.Reflection

Public Class usrAdmGuiaAgente

#Region "::: VARIAVEIS :::"

    'HTML embutido no executável (Resources\guia-comandos-agente.html, Build Action = Embedded Resource)
    Private Const gcRecursoGuia As String = "Documentacti.guia-comandos-agente.html"

#End Region

#Region "::: CONTROLES :::"

#Region "::: GERAL :::"

    Private Sub usrAdmGuiaAgente_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Call ConfigurarUserControl()

    End Sub

#End Region

#End Region

#Region "::: FUNCTION / SUB :::"

#Region "::: GERAL :::"

    Private Sub ConfigurarUserControl()

        Try

            Cursor.Current = Cursors.WaitCursor

            wbGuia.DocumentText = CarregarGuia()

            Cursor.Current = Cursors.Default

        Catch ex As Exception
            Call TratarErro(ex)
        End Try

    End Sub

    Private Function CarregarGuia() As String

        Try

            Using oStream As Stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(gcRecursoGuia)

                If IsNothing(oStream) Then Return "<html><body>Guia do agente não encontrado.</body></html>"

                Using oReader As New StreamReader(oStream, System.Text.Encoding.UTF8)
                    Return oReader.ReadToEnd()
                End Using

            End Using

        Catch ex As Exception
            Throw ex
        End Try

    End Function

    Private Sub TratarErro(ByVal ex As Exception)

        Call TratamentoErro(ex, "Guia Agente")

    End Sub

#End Region

#End Region

End Class
