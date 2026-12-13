Imports System.Reflection
Imports DWSIM.Interfaces

Namespace PlantSystems

    ''' <summary>
    ''' Makes the documents of a plant system through the CAD tools of the SolidCraft extension (its PFD and P&amp;ID,
    ''' the data sheets and drawings of its equipment, and the system as a simulation file), found by name among the
    ''' loaded assemblies so that the interfaces don't need a reference to the extension.
    ''' </summary>
    Public Class PlantSystemDocuments

        Public Class Result
            Public Property Folder As String = ""
            Public Property Files As New List(Of String)
            Public Property Errors As New List(Of String)
        End Class

        Private Shared Function CadExportType() As Type
            For Each a In AppDomain.CurrentDomain.GetAssemblies()
                Dim t As Type = Nothing
                Try
                    t = a.GetType("DWSIM.Extensions.SolidCraft.CadExport", False)
                Catch ex As Exception
                End Try
                If t IsNot Nothing Then Return t
            Next
            Return Nothing
        End Function

        ''' <summary>Whether the CAD tools are loaded.</summary>
        Public Shared ReadOnly Property Available As Boolean
            Get
                Return CadExportType() IsNot Nothing
            End Get
        End Property

        ''' <summary>Makes the documents of the system with the id, or gives Nothing when the CAD tools aren't loaded.</summary>
        Public Shared Function Make(fs As IFlowsheet, id As String) As Result
            Dim t = CadExportType()
            If t Is Nothing Then Return Nothing
            Dim m = t.GetMethod("ExportSystemDocuments", BindingFlags.Public Or BindingFlags.Static)
            If m Is Nothing Then Return Nothing
            Dim args = m.GetParameters().Select(Function(p) If(p.Position = 0, CObj(fs), If(p.Position = 1, CObj(id), Nothing))).ToArray()
            Dim r As Object
            Try
                r = m.Invoke(Nothing, args)
            Catch ex As TargetInvocationException
                Throw If(ex.InnerException, ex)
            End Try
            Dim result As New Result
            If r Is Nothing Then Return result
            Dim rt = r.GetType()
            result.Folder = CStr(rt.GetField("Folder")?.GetValue(r))
            Dim files = TryCast(rt.GetField("Files")?.GetValue(r), IEnumerable(Of String))
            If files IsNot Nothing Then result.Files.AddRange(files)
            Dim errors = TryCast(rt.GetField("Errors")?.GetValue(r), IEnumerable(Of String))
            If errors IsNot Nothing Then result.Errors.AddRange(errors)
            Return result
        End Function

    End Class

End Namespace
