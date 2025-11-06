Imports System.Collections.ObjectModel
Imports Dorlet.FireDS.Common
Imports System.Linq

Public Class FireStations
    Inherits Collection(Of IFireDS)

    Public Delegate Sub StationStateEventHandler(ByVal Station As IFireDS)
    Public Event StationStateChanged As StationStateEventHandler

    Public Delegate Sub MessageEventHandler(ByVal Message As String)
    Public Event Message As MessageEventHandler

    Public Class Elemento
        Public NumCentral As Integer
        Public Lazo As Integer
        Public Elemento As Integer
        Public TipoElemento As EnumTipoElemento
        Public Tag As String
    End Class

    Public Sub AddStation(ByVal station As IFireDS)
        AddHandler station.ElementoCentralActivado, AddressOf OnElementoCentralActivado
        AddHandler station.ElementoCentralPreAlarma, AddressOf OnElementoCentralPreAlarma
        AddHandler station.ElementoCentralDesactivado, AddressOf OnElementoCentralDesactivado
        AddHandler station.PuestaEnAveria, AddressOf OnPuestaEnAveria
        AddHandler station.QuitarDeAveria, AddressOf OnQuitarDeAveria
        AddHandler station.ResetCentralEvent, AddressOf OnResetCentral
        AddHandler station.NuevoElementoCentral, AddressOf OnNuevoElementoCentral
        AddHandler station.RespuestaConsultaLazo, AddressOf OnRespuestaConsultaLazo
        AddHandler station.InicioFalloCentral, AddressOf OnInicioFalloCentral
        AddHandler station.FinFalloCentral, AddressOf OnFinFalloCentral
        AddHandler station.InicioFueraServicio, AddressOf OnInicioFueraServicio
        AddHandler station.FinFueraServicio, AddressOf OnFinFueraServicio
        AddHandler station.CambioValorAnalogico, AddressOf OnCambioValorAnalogico
        AddHandler station.Mensaje, AddressOf OnMessage
        AddHandler station.StateChanged, AddressOf OnStationStateChanged

        Add(station)
    End Sub

    Public Sub RemoveStation(ByVal station As IFireDS)
        RemoveHandler station.ElementoCentralActivado, AddressOf OnElementoCentralActivado
        RemoveHandler station.ElementoCentralPreAlarma, AddressOf OnElementoCentralPreAlarma
        RemoveHandler station.ElementoCentralDesactivado, AddressOf OnElementoCentralDesactivado
        RemoveHandler station.PuestaEnAveria, AddressOf OnPuestaEnAveria
        RemoveHandler station.QuitarDeAveria, AddressOf OnQuitarDeAveria
        RemoveHandler station.ResetCentralEvent, AddressOf OnResetCentral
        RemoveHandler station.NuevoElementoCentral, AddressOf OnNuevoElementoCentral
        RemoveHandler station.RespuestaConsultaLazo, AddressOf OnRespuestaConsultaLazo
        RemoveHandler station.InicioFalloCentral, AddressOf OnInicioFalloCentral
        RemoveHandler station.FinFalloCentral, AddressOf OnFinFalloCentral
        RemoveHandler station.InicioFueraServicio, AddressOf OnInicioFueraServicio
        RemoveHandler station.FinFueraServicio, AddressOf OnFinFueraServicio
        RemoveHandler station.CambioValorAnalogico, AddressOf OnCambioValorAnalogico
        RemoveHandler station.Mensaje, AddressOf OnMessage
        RemoveHandler station.StateChanged, AddressOf OnStationStateChanged

        Remove(station)
    End Sub

    Public Sub ConnectStation(ip As String, port As Integer, elementos() As UDTDispositivosCentral)
        Try
            Items.FirstOrDefault(Function(x) x.IP = ip And x.Port = port)?.Connect()
            Items.FirstOrDefault(Function(x) x.IP = ip And x.Port = port)?.IniciarMantenimiento(elementos)
        Catch ex As Exception
            RaiseEvent Message("Error FireStations.ConnectStation" + ex.Message)
        End Try
    End Sub

    Public Sub DisconnectStation(ip As String, port As Integer)
        Try
            Items.FirstOrDefault(Function(x) x.IP = ip And x.Port = port)?.Disconnect()
        Catch ex As Exception
            RaiseEvent Message("Error FireStations.ConnectStation" + ex.Message)
        End Try
    End Sub

    Public Sub ConnectAll()
        Try
            Items.Where(Function(x) x.State <> FireDSState.Connect).ToList().ForEach(Sub(y) y.Connect())
        Catch ex As Exception
            RaiseEvent Message("Error FireStations.ConnectAll" + ex.Message)
        End Try
    End Sub

    Public Sub DisconnectAll()
        Try
            Items.Where(Function(x) x.State = FireDSState.Connect).ToList().ForEach(Sub(y) y.Disconnect())
        Catch ex As Exception
            RaiseEvent Message("Error FireStations.DisconnectAll" + ex.Message)
        End Try
    End Sub

    Public Sub SendTime(ip As String, port As Integer, id As Integer, panel As Integer)
        Try
            Items.FirstOrDefault(Function(x) x.IP = ip And x.Port = port)?.EnviarHora(id, panel)
        Catch ex As Exception
            RaiseEvent Message("Error FireStations.SendTime" + ex.Message)
        End Try
    End Sub

    Public Sub MuteBuzzer(iP As String, port As Integer, id As Integer, panel As Integer)
        Try
            Items.FirstOrDefault(Function(x) x.IP = iP And x.Port = port)?.SilenciarZumbador(id, panel)
        Catch ex As Exception
            RaiseEvent Message("Error FireStations.MuteBuzzer" + ex.Message)
        End Try
    End Sub
    Public Sub MuteBuzzerPRO(iP As String, port As Integer, device As Elemento, deviceStatus As enCambioEstadoDispositivo)
        Try
            Items.FirstOrDefault(Function(x) x.IP = iP And x.Port = port)?.SilenciarZumbador(device.NumCentral, device.Lazo, device.Elemento, device.TipoElemento)
        Catch ex As Exception
            RaiseEvent Message("Error FireStations.MuteSirens" + ex.Message)
        End Try

    End Sub
    Public Sub MuteSirens(iP As String, port As Integer, id As Integer, panel As Integer)
        Try
            Items.FirstOrDefault(Function(x) x.IP = iP And x.Port = port)?.SilenciarSirenas(id, panel)
        Catch ex As Exception
            RaiseEvent Message("Error FireStations.MuteSirens" + ex.Message)
        End Try

    End Sub
    Public Sub MuteSirensPRO(iP As String, port As Integer, device As Elemento, deviceStatus As enCambioEstadoDispositivo)
        Try
            Items.FirstOrDefault(Function(x) x.IP = iP And x.Port = port)?.SilenciarSirenas(device.NumCentral, device.Lazo, device.Elemento, device.TipoElemento)
        Catch ex As Exception
            RaiseEvent Message("Error FireStations.MuteSirens" + ex.Message)
        End Try

    End Sub
    Public Sub ChangeDeviceStatus(iP As String, port As Integer, device As Integer, deviceStatus As enCambioEstadoDispositivo)
        Try
            Items.FirstOrDefault(Function(x) x.IP = iP And x.Port = port)?.CambiarEstadoDispositivo(device, deviceStatus)
        Catch ex As Exception
            RaiseEvent Message("Error FireStations.ChangeDeviceStatus" + ex.Message)
        End Try
    End Sub

    Public Sub AnularElemento(iP As String, port As Integer, device As Elemento, deviceStatus As enCambioEstadoDispositivo)
        Try
            Items.FirstOrDefault(Function(x) x.IP = iP And x.Port = port)?.AnularElemento(device.NumCentral, device.Lazo, device.Elemento, device.TipoElemento)
        Catch ex As Exception
            RaiseEvent Message("Error FireStations.ChangeDeviceStatus" + ex.Message)
        End Try
    End Sub

    Public Sub HabilitarElemento(iP As String, port As Integer, device As Elemento, deviceStatus As enCambioEstadoDispositivo)
        Try
            Items.FirstOrDefault(Function(x) x.IP = iP And x.Port = port)?.HabilitarElemento(device.NumCentral, device.Lazo, device.Elemento, device.TipoElemento)
        Catch ex As Exception
            RaiseEvent Message("Error FireStations.ChangeDeviceStatus" + ex.Message)
        End Try
    End Sub
    Public Sub ActivarSirena(iP As String, port As Integer, device As Elemento, deviceStatus As enCambioEstadoDispositivo)
        Try
            Items.FirstOrDefault(Function(x) x.IP = iP And x.Port = port)?.ActivarSirena(device.NumCentral, device.Lazo, device.Elemento, device.TipoElemento)
        Catch ex As Exception
            RaiseEvent Message("Error FireStations.ChangeDeviceStatus" + ex.Message)
        End Try
    End Sub
    Public Sub DesactivarSirena(iP As String, port As Integer, device As Elemento, deviceStatus As enCambioEstadoDispositivo)
        Try
            Items.FirstOrDefault(Function(x) x.IP = iP And x.Port = port)?.DesActivarSirena(device.NumCentral, device.Lazo, device.Elemento, device.TipoElemento)
        Catch ex As Exception
            RaiseEvent Message("Error FireStations.ChangeDeviceStatus" + ex.Message)
        End Try
    End Sub

    Public Sub ResetPanel(iP As String, port As Integer, panel As UShort)
        Try
            Items.FirstOrDefault(Function(x) x.IP = iP And x.Port = port)?.ResetPanel(panel)
        Catch ex As Exception
            RaiseEvent Message("Error FireStations.ResetPanel" + ex.Message)
        End Try
    End Sub

    Public Sub ResetCentral(iP As String, port As Integer, panel As Integer)
        Try
            Items.FirstOrDefault(Function(x) x.IP = iP And x.Port = port)?.ResetCentral(panel, False)
        Catch ex As Exception
            RaiseEvent Message("Error FireStations.ResetPanel" + ex.Message)
        End Try
    End Sub
    Public Sub ResetCentral(iP As String, port As Integer, panel As Integer, Optional tag As String = "")
        Try
            Items.FirstOrDefault(Function(x) x.IP = iP And x.Port = port)?.ResetCentral(panel,, tag)
        Catch ex As Exception
            RaiseEvent Message("Error FireStations.ResetPanel" + ex.Message)
        End Try
    End Sub
    Public Sub ResetCentralPRO(iP As String, port As Integer, panel As Integer, lazo As Integer, elemento As Integer)
        Try
            Items.FirstOrDefault(Function(x) x.IP = iP And x.Port = port)?.ResetCentral(panel, lazo, elemento)
        Catch ex As Exception
            RaiseEvent Message("Error FireStations.ResetPanel" + ex.Message)
        End Try
    End Sub
    Public Sub ElementStatus(iP As String, port As Integer, panel As UShort)
        Try
            Items.FirstOrDefault(Function(x) x.IP = iP And x.Port = port)?.EstadoElementos(panel)
        Catch ex As Exception
            RaiseEvent Message("Error FireStations.ElementStatus" + ex.Message)
        End Try
    End Sub

    'Eventos
    Private Sub OnElementoCentralActivado(Lazo As Integer, NumElemento As Integer, TipoElemento As EnumTipoElemento, Central As Integer, Fecha As Date, Mensaje As String, Tag As String)
        RaiseEvent Message("OnDeviceAlarm => Central: " + Central.ToString() +
                           " / " + Lazo.ToString() + " / " + NumElemento.ToString() +
                           ", Type: " + TipoElemento.ToString() +
                           ", Central: " + Central.ToString() +
                           ", Date: " + Fecha.ToString() +
                           ", Message: " + Mensaje +
                           ", Tag: " + Tag
                            )
    End Sub

    Private Sub OnElementoCentralPreAlarma(Lazo As Long, NumElemento As Long, TipoElemento As EnumTipoElemento, Central As Long, Fecha As Date, Mensaje As String, Tag As String)
        RaiseEvent Message("OnDevicePreAlarm => Central: " + Central.ToString() +
                           " / " + Lazo.ToString() + " / " + NumElemento.ToString() +
                           ", Type: " + TipoElemento.ToString() +
                           ", Central: " + Central.ToString() +
                           ", Date: " + Fecha.ToString() +
                           ", Message: " + Mensaje +
                           ", Tag: " + Tag
                            )
    End Sub

    Private Sub OnElementoCentralDesactivado(Lazo As Integer, NumElemento As Integer, TipoElemento As EnumTipoElemento, Central As Integer, Fecha As Date, Mensaje As String, Tag As String)
        RaiseEvent Message("OnDeviceEnabled => Central: " + Central.ToString() +
                           " / " + Lazo.ToString() + " / " + NumElemento.ToString() +
                           ", Type: " + TipoElemento.ToString() +
                           ", Central: " + Central.ToString() +
                           ", Date: " + Fecha.ToString() +
                           ", Message: " + Mensaje +
                           ", Tag: " + Tag
                            )
    End Sub

    Private Sub OnPuestaEnAveria(Lazo As Integer, NumElemento As Integer, TipoElemento As EnumTipoElemento, Central As Integer, Fecha As Date, Mensaje As String, Tag As String)
        RaiseEvent Message("OnDeviceFault => Central: " + Central.ToString() +
                           " / " + Lazo.ToString() + " / " + NumElemento.ToString() +
                           ", Type: " + TipoElemento.ToString() +
                           ", Central: " + Central.ToString() +
                           ", Date: " + Fecha.ToString() +
                           ", Message: " + Mensaje +
                           ", Tag: " + Tag
                            )
    End Sub

    Private Sub OnQuitarDeAveria(Lazo As Integer, NumElemento As Integer, TipoElemento As EnumTipoElemento, Central As Integer, Fecha As Date, Mensaje As String, Tag As String)
        RaiseEvent Message("OnDeviceEndFault => Central: " + Central.ToString() +
                           " / " + Lazo.ToString() + " / " + NumElemento.ToString() +
                           ", Type: " + TipoElemento.ToString() +
                           ", Central: " + Central.ToString() +
                           ", Date: " + Fecha.ToString() +
                           ", Message: " + Mensaje +
                           ", Tag: " + Tag
                            )
    End Sub

    Private Sub OnResetCentral(Central As Integer, Fecha As Date)
        RaiseEvent Message("OnResetCentralEvent => Central: " + Central.ToString() + ", Date: " + Fecha.ToString())
    End Sub

    Private Sub OnNuevoElementoCentral(NuevoElemento As UDTDispositivosCentral)
        RaiseEvent Message("OnNuevoElementoCentral => NuevoElemento: " + NuevoElemento.ToString())
    End Sub

    Private Sub OnRespuestaConsultaLazo(Lazo As Integer, Sensores As String, Modulos As String)
        RaiseEvent Message("OnRespuestaConsultaLazo => Lazo: " + Lazo.ToString() +
                           ", Sensores: " + Sensores.ToString() +
                           ", Modulos: " + Modulos.ToString()
                           )
    End Sub

    Private Sub OnInicioFalloCentral(Central As Integer, Fecha As Date, Mensaje As String)
        RaiseEvent Message("OnStartFaultCentral => Central: " + Central.ToString() +
                           ", Date: " + Fecha.ToString() +
                           ", Message: " + Mensaje
                           )
    End Sub

    Private Sub OnFinFalloCentral(Central As Integer, Fecha As Date, Mensaje As String)
        RaiseEvent Message("OnEndFaultCentral => Central: " + Central.ToString() +
                           ", Date: " + Fecha.ToString() +
                           ", Message: " + Mensaje
                           )
    End Sub

    Private Sub OnFinFueraServicio(Lazo As Integer, NumElemento As Integer, TipoElemento As EnumTipoElemento, Central As Integer, Fecha As Date, Mensaje As String, Tag As String)
        RaiseEvent Message("OnDeviceEndtDisabled => Central: " + Central.ToString() +
                           " / " + Lazo.ToString() + " / " + NumElemento.ToString() +
                           ", Type: " + TipoElemento.ToString() +
                           ", Central: " + Central.ToString() +
                           ", Date: " + Fecha.ToString() +
                           ", Message: " + Mensaje +
                           ", Tag: " + Tag
                           )
    End Sub

    Private Sub OnInicioFueraServicio(Lazo As Integer, NumElemento As Integer, TipoElemento As EnumTipoElemento, Central As Integer, Fecha As Date, Mensaje As String, Tag As String)
        RaiseEvent Message("OnDeviceDisabled => Central: " + Central.ToString() +
                           " / " + Lazo.ToString() + " / " + NumElemento.ToString() +
                           ", Type: " + TipoElemento.ToString() +
                           ", Central: " + Central.ToString() +
                           ", Date: " + Fecha.ToString() +
                           ", Message: " + Mensaje +
                           ", Tag: " + Tag
                           )
    End Sub

    Private Sub OnCambioValorAnalogico(Lazo As Integer, NumElemento As Integer, TipoElemento As EnumTipoElemento, Valor As Single, Central As Integer)
        RaiseEvent Message("OnChangeAnalogicValue => Central: " + Central.ToString() +
                           " / " + Lazo.ToString() + " / " + NumElemento.ToString() +
                           ", Type: " + TipoElemento.ToString() +
                           ", Valor: " + Valor.ToString() +
                           ", Central: " + Central.ToString()
                           )
    End Sub

    Private Sub OnMessage(Texto As String)
        RaiseEvent Message(Texto)
    End Sub

    Private Sub OnStationStateChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim station As IFireDS = DirectCast(sender, IFireDS)
        RaiseEvent StationStateChanged(station)
    End Sub
End Class
