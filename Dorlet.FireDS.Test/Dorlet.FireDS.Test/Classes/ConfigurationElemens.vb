Imports System.Configuration

Public Class ConfigurationElements
    Inherits ConfigurationSection

    <ConfigurationProperty("", IsRequired:=False, IsDefaultCollection:=True)>
    Public Property Elements As ElementsCollection
        Get
            Return CType(Me(""), ElementsCollection)
        End Get
        Set(ByVal value As ElementsCollection)
            Me("") = value
        End Set
    End Property
End Class

Public Class ElementsCollection
    Inherits ConfigurationElementCollection

    Protected Overrides Function CreateNewElement() As ConfigurationElement
        Return New Element()
    End Function

    Protected Overrides Function GetElementKey(ByVal element As ConfigurationElement) As Object
        Return (CType(element, Element)).Id
    End Function
End Class

Public Class Element
    Inherits ConfigurationElement

    <ConfigurationProperty("id", IsKey:=False, IsRequired:=False)>
    Public Property Id As String
        Get
            Return Me("id")
        End Get
        Set(ByVal value As String)
            Me("id") = value
        End Set
    End Property

    <ConfigurationProperty("central", IsRequired:=True)>
    Public Property Central As String
        Get
            Return Me("central")
        End Get
        Set(ByVal value As String)
            Me("central") = value
        End Set
    End Property

    <ConfigurationProperty("lazo", IsRequired:=True)>
    Public Property Lazo As String
        Get
            Return Me("lazo")
        End Get
        Set(ByVal value As String)
            Me("lazo") = value
        End Set
    End Property

    <ConfigurationProperty("tipo", IsRequired:=True)>
    Public Property TipoElemento As String
        Get
            Return Me("tipo")
        End Get
        Set(ByVal value As String)
            Me("tipo") = value
        End Set
    End Property

    <ConfigurationProperty("numI", IsRequired:=True)>
    Public Property NumI As String
        Get
            Return Me("numI")
        End Get
        Set(ByVal value As String)
            Me("numI") = value
        End Set
    End Property

    <ConfigurationProperty("numF", IsRequired:=True)>
    Public Property NumF As String
        Get
            Return Me("numF")
        End Get
        Set(ByVal value As String)
            Me("numF") = value
        End Set
    End Property

End Class
