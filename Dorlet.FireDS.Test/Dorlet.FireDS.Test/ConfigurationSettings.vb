Imports System.Collections.Specialized
Imports System.Xml
Imports System.IO

Public Class ConfigurationSettings
    Private Shared AppSettings As NameValueCollection
    Private Shared ConfigFile As String
    Private Shared mAppPath As String

    Private Shared oXml As XmlDocument

    Private Shared CnfgCargada As Boolean

    Public Shared ReadOnly Property AppPath() As String
        Get
            If String.IsNullOrEmpty(mAppPath) Then
                mAppPath = AppDomain.CurrentDomain.BaseDirectory
            End If
            AppPath = mAppPath
        End Get
    End Property

    Private Shared Sub LoadConfig()
        Try
            If (System.IO.File.Exists(ConfigFile)) Then
                AppSettings.Clear()
                oXml.Load(ConfigFile)

                Dim oList As XmlNodeList = oXml.GetElementsByTagName("appSettings")

                For Each oNode As XmlNode In oList
                    For Each oKey As XmlNode In oNode.ChildNodes
                        If Not oKey.Name.Equals("#comment") Then
                            AppSettings.Add(oKey.Attributes("key").Value, oKey.Attributes("value").Value)
                        End If
                    Next
                Next
            End If

            CnfgCargada = True
        Catch ex As Exception

        End Try
    End Sub

    Public Shared Function GetSetting(ByVal StrKey As String, _
                          ByVal StrDefault As String) As String

        If Not CnfgCargada Then
            LoadConfig()
        End If

        Dim Value As String = AppSettings(StrKey)

        If (Value Is Nothing) Then
            GetSetting = StrDefault
        Else
            GetSetting = Value
        End If
    End Function


    Public Shared Sub SetSetting(ByVal StrKey As String, _
                             ByVal StrValue As String)
        Dim Node As XmlNode = oXml.SelectSingleNode( _
           "configuration/appSettings/add[@key='" + StrKey + "']")
        Node.Attributes("value").Value = StrValue
        oXml.Save(ConfigFile)

        LoadConfig()
    End Sub

    Shared Sub New()
        AppSettings = New NameValueCollection
        ConfigFile = Path.Combine(AppPath, "Dorlet.FireDS.Test.exe.config")
        oXml = New XmlDocument
    End Sub

End Class

