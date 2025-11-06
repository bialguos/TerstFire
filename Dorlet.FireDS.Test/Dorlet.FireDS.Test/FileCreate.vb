Imports System.IO
Imports System.Timers

Public Class FileCreate
    Private lockerWrite As Object = New Object()
    Private mfolderPath As String
    Private mfileName As String

    Public Sub New(ByVal folderPath As String, ByVal filename As String)
        mfolderPath = folderPath
        mfileName = filename
    End Sub

    ' Método para verificar si el archivo existe
    Public Sub WriteFile(ByVal Panel As String, ByVal NGN As String, ByVal NNN As String, ByVal Tipo As String, ByVal Numb As String, ByVal SubN As String, ByVal CompoundDateDesc As String)
        SyncLock lockerWrite

            Try

                Dim fullPath As String = Path.Combine(mfolderPath, mfileName)
                Dim Linea As String = Panel + "," +
                                      NGN + "," +
                                      NNN + "," +
                                      Tipo + "," +
                                      Numb + "," +
                                      SubN + "," +
                                      CompoundDateDesc

                Using lector As New StreamWriter(fullPath, FileMode.Append)
                    lector.WriteLine(Linea)
                End Using

            Catch ex As Exception
                Console.WriteLine($"Error al escribir el archivo: {ex.Message}")
            End Try

        End SyncLock

    End Sub

End Class

