Imports System.Configuration

Public Class ConfigurationStations
    Inherits ConfigurationSection

    <ConfigurationProperty("", IsRequired:=False, IsDefaultCollection:=True)>
    Public Property Stations As StationsCollection
        Get
            Return CType(Me(""), StationsCollection)
        End Get
        Set(ByVal value As StationsCollection)
            Me("") = value
        End Set
    End Property
End Class

Public Class StationsCollection
    Inherits ConfigurationElementCollection

    Protected Overrides Function CreateNewElement() As ConfigurationElement
        Return New Station()
    End Function

    Protected Overrides Function GetElementKey(ByVal element As ConfigurationElement) As Object
        Return (CType(element, Station)).Id
    End Function
End Class

Public Class Station
    Inherits ConfigurationElement

    <ConfigurationProperty("id", IsKey:=False, IsRequired:=True)>
    Public Property Id As String
        Get
            Return Me("id")
        End Get
        Set(ByVal value As String)
            Me("id") = value
        End Set
    End Property

    <ConfigurationProperty("ip", IsRequired:=True)>
    Public Property IP As String
        Get
            Return Me("ip")
        End Get
        Set(ByVal value As String)
            Me("ip") = value
        End Set
    End Property

    <ConfigurationProperty("port", IsRequired:=True)>
    Public Property Port As String
        Get
            Return Me("port")
        End Get
        Set(ByVal value As String)
            Me("port") = value
        End Set
    End Property

    <ConfigurationProperty("user", IsRequired:=False)>
    Public Property User As String
        Get
            Return Me("user")
        End Get
        Set(ByVal value As String)
            Me("user") = value
        End Set
    End Property

    <ConfigurationProperty("password", IsRequired:=False)>
    Public Property Password As String
        Get
            Return Me("password")
        End Get
        Set(ByVal value As String)
            Me("password") = value
        End Set
    End Property

    <ConfigurationProperty("central", IsRequired:=False)>
    Public Property Central As String
        Get
            Return Me("central")
        End Get
        Set(ByVal value As String)
            Me("central") = value
        End Set
    End Property
End Class