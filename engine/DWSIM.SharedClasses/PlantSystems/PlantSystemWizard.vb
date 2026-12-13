Imports System.Reflection
Imports DWSIM.Interfaces

Namespace PlantSystems

    ''' <summary>
    ''' Opens the Auxiliary Systems wizard of DWSIM Pro (in the Pipe Network extension), found by name among the loaded
    ''' assemblies, in the window of the interface (<see cref="GlobalSettings.Settings.ShowWelcomeWizard"/>).
    ''' </summary>
    Public Class PlantSystemWizard

        Private Const TypeName As String = "DWSIM.UnitOperations.PipeNetwork.Auxiliary.AuxiliarySystemsWizard"

        Private Shared Function WizardType() As Type
            For Each a In AppDomain.CurrentDomain.GetAssemblies()
                Dim t As Type = Nothing
                Try
                    t = a.GetType(TypeName, False)
                Catch ex As Exception
                End Try
                If t IsNot Nothing Then Return t
            Next
            Return Nothing
        End Function

        ''' <summary>Whether the wizard is loaded and the interface can show it.</summary>
        Public Shared ReadOnly Property Available As Boolean
            Get
                Return GlobalSettings.Settings.ShowWelcomeWizard IsNot Nothing AndAlso WizardType() IsNot Nothing
            End Get
        End Property

        ''' <summary>Shows the wizard over a flowsheet; gives True when the user finished it.</summary>
        Public Shared Async Function ShowAsync(owner As Object, fs As IFlowsheet) As Threading.Tasks.Task(Of Boolean)
            Dim t = WizardType()
            If t Is Nothing OrElse GlobalSettings.Settings.ShowWelcomeWizard Is Nothing Then Return False
            Dim create = t.GetMethods(BindingFlags.Public Or BindingFlags.Static).FirstOrDefault(Function(m) m.Name = "Create")
            If create Is Nothing Then Return False
            Dim args = create.GetParameters().Select(Function(p) If(p.Position = 0, CObj(fs), Nothing)).ToArray()
            Dim wizard As Object
            Try
                wizard = create.Invoke(Nothing, args)
            Catch ex As TargetInvocationException
                Throw If(ex.InnerException, ex)
            End Try
            Return Await GlobalSettings.Settings.ShowWelcomeWizard(owner, wizard)
        End Function

    End Class

End Namespace
