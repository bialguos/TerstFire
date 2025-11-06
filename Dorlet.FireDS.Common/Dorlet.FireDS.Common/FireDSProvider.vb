
Imports System.Reflection

Public Class FireDSProvider
    Private Shared _SupportedFireList As List(Of SupportedFireDS)
    Private Shared _supportedFireDictionary As Dictionary(Of FireDSType, SupportedFireDS)
    Private Sub New()

    End Sub

    Public Structure SupportedFireDS
        Public Description As String
        Public Type As FireDSType
        Public AssemblyName As String
        Public AssemblyFolder As String
        Public InstanceName As String
    End Structure

    Public Class Myobject
        Public obj As Object
        Public Type As FireDSType
    End Class

    Private Shared ReadOnly Property SupportedFireDictionary() As Dictionary(Of FireDSType, SupportedFireDS)
        Get
            If _supportedFireDictionary Is Nothing Then
                SupportedFireDSList()
            End If
            Return _SupportedFireDictionary
        End Get
    End Property

    Public Shared Function SupportedFireDSList() As List(Of SupportedFireDS)
        If _SupportedFireList Is Nothing Then
            _supportedFireDictionary = New Dictionary(Of FireDSType, SupportedFireDS)()
            _SupportedFireList = SupportedFireDSListAll()

            For Each sm As SupportedFireDS In _SupportedFireList
                _supportedFireDictionary.Add(sm.Type, sm)
            Next
        End If
        Return _SupportedFireList
    End Function
    Private Shared Function SupportedFireDSListAll() As List(Of SupportedFireDS)
        Dim list As List(Of SupportedFireDS) = New List(Of SupportedFireDS)
        Dim supportedFires As SupportedFireDS

        supportedFires = New SupportedFireDS
        supportedFires.Description = "*Emulator"
        supportedFires.Type = FireDSType.Emulador
        supportedFires.AssemblyName = "Dorlet.FireDs.Emulator"
        supportedFires.InstanceName = "Emulator"
        list.Add(supportedFires)

        supportedFires.Description = "*Aguilera"
        supportedFires.Type = FireDSType.cdAguilera
        supportedFires.AssemblyName = ""
        supportedFires.InstanceName = ""
        list.Add(supportedFires)

        supportedFires.Description = "Aguilera15"
        supportedFires.Type = FireDSType.cdAguilera15
        supportedFires.AssemblyName = ""
        supportedFires.InstanceName = ""
        list.Add(supportedFires)

        supportedFires.Description = "Algorinet"
        supportedFires.Type = FireDSType.cdAlgorinet
        supportedFires.AssemblyName = ""
        supportedFires.InstanceName = ""
        list.Add(supportedFires)

        supportedFires.Description = "*Bosch"
        supportedFires.Type = FireDSType.cdBosch
        supportedFires.AssemblyName = ""
        supportedFires.InstanceName = ""

        list.Add(supportedFires)
        supportedFires.Description = "BoschOPC"
        supportedFires.Type = FireDSType.cdBoschOPC
        supportedFires.AssemblyName = "Dorlet.FireDS.BoschOPC"
        supportedFires.InstanceName = "BoschOPC"
        list.Add(supportedFires)

        supportedFires.Description = "Cerberus"
        supportedFires.Type = FireDSType.cdCerberus
        supportedFires.AssemblyName = ""
        supportedFires.InstanceName = ""
        list.Add(supportedFires)

        supportedFires.Description = "*Honeywell"
        supportedFires.Type = FireDSType.cdHoneywell
        supportedFires.AssemblyName = ""
        supportedFires.InstanceName = ""
        list.Add(supportedFires)

        supportedFires.Description = "*Kilsen"
        supportedFires.Type = FireDSType.cdKilsen
        supportedFires.AssemblyName = ""
        supportedFires.InstanceName = ""
        list.Add(supportedFires)

        supportedFires.Description = "*Notifier"
        supportedFires.Type = FireDSType.cdNotifier
        supportedFires.AssemblyName = ""
        supportedFires.InstanceName = ""
        list.Add(supportedFires)

        supportedFires.Description = "Notifier ID3000"
        supportedFires.Type = FireDSType.cdNotifier328
        supportedFires.AssemblyName = "Dorlet.FireDS.Notifier3000"
        supportedFires.InstanceName = "Notifier"
        list.Add(supportedFires)

        supportedFires.Description = "Notifier AFP400"
        supportedFires.Type = FireDSType.cdNotifierAFP400
        supportedFires.AssemblyName = ""
        supportedFires.InstanceName = ""
        list.Add(supportedFires)

        supportedFires.Description = "*Notifier AM6000"
        supportedFires.Type = FireDSType.cdNotifierAM6000
        supportedFires.AssemblyName = ""
        supportedFires.InstanceName = ""
        list.Add(supportedFires)

        supportedFires.Description = "*Notifier ID1000"
        supportedFires.Type = FireDSType.cdNotifierID1000
        supportedFires.AssemblyName = ""
        supportedFires.InstanceName = ""
        list.Add(supportedFires)

        supportedFires.Description = "*Notifier Nueva"
        supportedFires.Type = FireDSType.cdNotifierNueva
        supportedFires.AssemblyName = ""
        supportedFires.InstanceName = ""
        list.Add(supportedFires)

        supportedFires.Description = "*Zettler"
        supportedFires.Type = FireDSType.cdZettler
        supportedFires.AssemblyName = ""
        supportedFires.InstanceName = ""
        list.Add(supportedFires)

        supportedFires.Description = "ZitonZCP2"
        supportedFires.Type = FireDSType.cdZitonZCP2
        supportedFires.AssemblyName = ""
        supportedFires.InstanceName = ""
        list.Add(supportedFires)

        supportedFires.Description = "Esser"
        supportedFires.Type = FireDSType.cdEsser
        supportedFires.AssemblyName = ""
        supportedFires.InstanceName = ""
        list.Add(supportedFires)

        supportedFires.Description = "KilsenIP"
        supportedFires.Type = FireDSType.cdKilsenIP
        supportedFires.AssemblyName = "Dorlet.FireDS.KilsenIP"
        supportedFires.InstanceName = "ComunicacionKilsen"
        list.Add(supportedFires)

        supportedFires.Description = "DetNov CAD 150"
        supportedFires.Type = FireDSType.cdDetNov
        supportedFires.AssemblyName = "Dorlet.FireDS.DetNov"
        supportedFires.InstanceName = "DetNov"
        list.Add(supportedFires)

        supportedFires.Description = "*Siemens OPC"
        supportedFires.Type = FireDSType.cdSiemensFS720
        supportedFires.AssemblyName = "Dorlet.FireDS.Siemens720"
        supportedFires.InstanceName = "Siemens720"
        list.Add(supportedFires)

        supportedFires.Description = "Advantronic"
        supportedFires.Type = FireDSType.cdAdvantronic
        supportedFires.AssemblyName = "Dorlet.FireDS.Advantronic"
        supportedFires.InstanceName = "Advant"
        list.Add(supportedFires)

        supportedFires.Description = "Advantronic Master"
        supportedFires.Type = FireDSType.cdAdvantronicMaster
        supportedFires.AssemblyName = "Dorlet.FireDS.Advantronic"
        supportedFires.InstanceName = "Advant"
        list.Add(supportedFires)

        supportedFires.Description = "INIM Max"
        supportedFires.Type = FireDSType.cdINIMMax
        supportedFires.AssemblyName = "Dorlet.FireDS.INIM"
        supportedFires.InstanceName = "INIM"
        list.Add(supportedFires)

        supportedFires.Description = "INIM Compact"
        supportedFires.Type = FireDSType.cdINIMCompact
        supportedFires.AssemblyName = "Dorlet.FireDS.INIM"
        supportedFires.InstanceName = "INIM"
        list.Add(supportedFires)

        supportedFires.Description = "DetNov CAD 250"
        supportedFires.Type = FireDSType.cdDetNov250
        supportedFires.AssemblyName = "Dorlet.FireDS.DetNov"
        supportedFires.InstanceName = "DetNov"
        list.Add(supportedFires)

        Dim list1 As List(Of SupportedFireDS) = New List(Of SupportedFireDS)
        For Each vItem As SupportedFireDS In list
            If Not vItem.Description.Contains("*") Then
                list1.Add(vItem)
            End If
        Next

        list1.Sort(Function(x, y) x.Description.CompareTo(y.Description))

        Return list1

    End Function

    Public Shared Function CreateInstance(ByVal type As Common.FireDSType) As IFireDS
        Dim obj As IFireDS = Nothing

        If SupportedFireDictionary.ContainsKey(type) Then
            Dim sm As SupportedFireDS = SupportedFireDictionary.Item(type)
            obj = CType(LoadComponent(sm.AssemblyName, sm.InstanceName), IFireDS)

            Select Case sm.AssemblyName
                Case "Dorlet.FireDS.Advantronic",
                     "Dorlet.FireDS.INIM",
                     "Dorlet.FireDS.DetNov"
                    obj.type = type
                    'Case Else
                    'obj = LoadComponent(sm.AssemblyName, sm.InstanceName)
                    'obj = CType(LoadComponent(sm.AssemblyName, sm.InstanceName), IFireDS)
            End Select
        Else
            obj = CType(LoadComponent("Dorlet.FireDS.Estandar", "FireDSEstandar"), IFireDS)
            obj.type = type
        End If

        Return obj

    End Function
    'Public Shared Function CreateInstance(ByVal type As FireDSType) As IFireDS
    '    Dim obj As IFireDS

    '    Select Case type
    '        Case FireDSType.Emulador
    '            Return LoadComponent("Dorlet.FireDS.Emulator", "FireDSEmulator")
    '        Case FireDSType.cdSiemensFS720
    '            Return LoadComponent("Dorlet.FireDS.Siemens720", "Siemens720")
    '        Case FireDSType.cdBoschOPC
    '            Return LoadComponent("Dorlet.FireDS.BoschOPC", "BoschOPC")
    '        Case FireDSType.cdNotifier328
    '            Return LoadComponent("Dorlet.FireDS.Notifier3000Std", "Notifier")
    '        Case FireDSType.cdDetNov
    '            obj = LoadComponent("Dorlet.FireDS.DetNov", "DetNov")
    '            Return obj
    '        Case FireDSType.cdDetNov250
    '            obj = LoadComponent("Dorlet.FireDS.DetNov", "DetNov")
    '            Return obj
    '        Case FireDSType.cdKilsenIP
    '            Return LoadComponent("Dorlet.FireDS.KilsenIP", "ComunicacionKilsen")
    '        Case FireDSType.cdAdvantronic,
    '             FireDSType.cdAdvantronicMaster
    '            obj = CType(LoadComponent("Dorlet.FireDS.Advantronic", "Advant"), IFireDS)
    '            obj.type = type
    '            Return obj

    '        Case FireDSType.cdINIMMax,
    '                FireDSType.cdINIMCompact
    '            obj = LoadComponent("Dorlet.FireDS.INIMStd", "INIM")
    '            obj.type = type
    '            Return obj
    '        Case Else
    '            'Threading.Thread.Sleep(20000)
    '            obj = LoadComponent("Dorlet.FireDS.Estandar", "FireDSEstandar")
    '            Return obj
    '    End Select
    'End Function

    Private Shared Function LoadComponent(ByVal pAssemblyName As String, ByVal pIntanceName As String) As Object
        Dim vAssembly As System.Reflection.Assembly
        Dim vObj As Object

        Try

            System.Diagnostics.Debug.WriteLine("Loading Assenbly " & pAssemblyName)
            vAssembly = System.Reflection.Assembly.Load(pAssemblyName)
            If vAssembly Is Nothing Then
                System.Diagnostics.Debug.WriteLine("Error Assembly " & pAssemblyName)
                Throw New Exception("Error Assenbly " & pAssemblyName)
            End If
            System.Diagnostics.Debug.WriteLine("Creating Instance " & pAssemblyName & "." & pIntanceName)

            vObj = vAssembly.CreateInstance(pAssemblyName & "." & pIntanceName, False)
            If vObj Is Nothing Then
                Throw New Exception("Error Instance " & pAssemblyName & "." & pIntanceName)
            End If
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Excepción: " & ex.ToString())
            If ex.InnerException IsNot Nothing Then
                System.Diagnostics.Debug.WriteLine("Excepción interna: " & ex.InnerException.ToString())
            End If
            Throw
        End Try


        'vObj = vAssembly.CreateInstance(pAssemblyName & "." & pIntanceName, False)
        'If vObj Is Nothing Then
        '    System.Diagnostics.Debug.WriteLine("Error Instance " & pAssemblyName & "." & pIntanceName)
        '    Throw New Exception("Error Instance " & pAssemblyName & "." & pIntanceName)
        'End If
        Return vObj
    End Function

End Class
