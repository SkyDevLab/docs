Namespace ca2215

    Public Class TypeA
        Implements IDisposable

        Private _disposed As Boolean

        Public Overloads Sub Dispose() Implements IDisposable.Dispose
            Dispose(True)
            GC.SuppressFinalize(Me)
        End Sub

        Protected Overridable Overloads Sub Dispose(disposing As Boolean)
            If _disposed Then
                Return
            End If

            If disposing Then
                ' Dispose managed resources owned by TypeA.
            End If

            ' Free unmanaged resources owned by TypeA, if any.

            _disposed = True
        End Sub

    End Class

    ' Violates CA2215 because it does not call MyBase.Dispose(disposing)
    Public Class ViolatingTypeB
        Inherits TypeA

        Private _disposed As Boolean

        Protected Overrides Sub Dispose(disposing As Boolean)
            If _disposed Then
                Return
            End If

            If disposing Then
                ' Dispose managed resources owned by ViolatingTypeB.
            End If

            _disposed = True

            ' Missing call to MyBase.Dispose(disposing)
        End Sub

    End Class

    ' Fixes the violation by properly calling MyBase.Dispose(disposing)
    Public Class CorrectTypeB
        Inherits TypeA

        Private _disposed As Boolean

        Protected Overrides Sub Dispose(disposing As Boolean)
            If _disposed Then
                Return
            End If

            If disposing Then
                ' Dispose managed resources owned by CorrectTypeB.
            End If

            _disposed = True

            ' Call base class Dispose to ensure base resources are released.
            MyBase.Dispose(disposing)
        End Sub

    End Class

End Namespace
