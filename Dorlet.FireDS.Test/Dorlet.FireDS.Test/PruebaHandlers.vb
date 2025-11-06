Imports System.Text

Public Class PruebaHandlers

    Public Event FalloEnergiaSalida(a, obSupplyFaultOut)
    Public Event PanelReset(a, obPanelReset)

    Private Const MAX_HILOS = 4
    Private vZDescription(MAX_HILOS) As StringBuilder

    Public Structure oGenericStruct
        Public Panel As UShort
        Public Lazo As Byte
        Public SubSystem As Byte
        Public Address As Byte
        Public Channel As Byte
        Public Input As Byte
        Public Output As Byte
        Public Role As Byte
        Public Type As Byte
        Public Zone As UShort
        Public MCP As Byte
        Public Fecha As StringBuilder
        Public ZDescription As StringBuilder
        Public Description As StringBuilder
    End Structure


    Public Sub New()

    End Sub

    Public Sub Prueba()
        Dim vFalloEnergiaSalida = New oGenericStruct
        With vFalloEnergiaSalida
            .Panel = 1
            .ZDescription = vZDescription(1)
        End With

        Dim vPanelReset = New oGenericStruct
        With vPanelReset
            .Panel = 2
        End With

        RaiseEvent FalloEnergiaSalida(1, vFalloEnergiaSalida)
        RaiseEvent PanelReset(2, vPanelReset)
    End Sub


End Class
