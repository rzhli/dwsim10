Imports System.IO
Imports System.Reflection
Imports DWSIM.Interfaces
Imports DWSIM.Localization

Namespace Welcome

    ''' <summary>The interfaces that show the welcome screen, as <see cref="IWelcomeCardHandler.Supports"/> receives them.</summary>
    Public NotInheritable Class WelcomeHost
        Public Const Classic As String = "classic"
        Public Const Avalonia As String = "avalonia"
        Private Sub New()
        End Sub
    End Class

    ''' <summary>The groups of cards on the start page, in the order the page shows them.</summary>
    Public NotInheritable Class WelcomeGroup

        Public Const Simulate As String = "simulate"
        Public Const SafetyRelief As String = "safety-relief"
        Public Const FlowProduction As String = "flow-production"
        Public Const Operation As String = "operation"
        Public Const Data As String = "data"

        Public Shared ReadOnly Order As String() = {Simulate, SafetyRelief, FlowProduction, Operation, Data}

        Private Sub New()
        End Sub

        ''' <summary>The title of a group, in the language of the interface.</summary>
        Public Shared Function Title(group As String) As String
            Select Case group
                Case Simulate : Return L10n.T("Simulate")
                Case SafetyRelief : Return L10n.T("Safety and Relief")
                Case FlowProduction : Return L10n.T("Flow and Production")
                Case Operation : Return L10n.T("Plant Operation")
                Case Data : Return L10n.T("Data")
                Case Else : Return group
            End Select
        End Function

    End Class

    ''' <summary>What the welcome screen does with a card for the current user and interface.</summary>
    Public Enum WelcomeCardState
        ''' <summary>The card runs.</summary>
        Available
        ''' <summary>The card runs, but the user's Patreon level is below the level of the card: the screen shows a lock, and a click opens the comparison of the levels.</summary>
        Locked
        ''' <summary>The tool of the card is part of the DWSIM Patreon Edition, which isn't installed: the screen shows a note, and a click opens the page of the Patreon Edition.</summary>
        NeedsPatreonEdition
        ''' <summary>The interface doesn't have the action of the card yet, and the screen doesn't show it.</summary>
        Hidden
    End Enum

    ''' <summary>A card of the start page of the welcome screen.</summary>
    Public Class WelcomeCard

        Public Property Id As String = ""
        Public Property Group As String = ""

        ''' <summary>The title and the description, in the language of the interface.</summary>
        Public Property Title As String = ""
        Public Property Description As String = ""

        ''' <summary>The name of the picture, without the extension: the files are &lt;name&gt;.png and &lt;name&gt;@2x.png in the welcome pictures folder.</summary>
        Public Property Picture As String = ""

        ''' <summary>The Patreon level the card needs (0 for everybody).</summary>
        Public Property RequiredLevel As Integer = 0

        ''' <summary>True when the tool of the card belongs to the DWSIM Patreon Edition (a Plus extension or an external extension).</summary>
        Public Property PatreonEdition As Boolean = False

        Public Overrides Function ToString() As String
            Return Id
        End Function

    End Class

    ''' <summary>
    ''' The cards of the start page of the welcome screen, and the handlers that give them their actions.
    ''' Both interfaces draw the same list, so that a card added here shows in both.
    ''' </summary>
    Public NotInheritable Class WelcomeCatalog

        Public Const NewSimulation As String = "new-simulation"
        Public Const DynamicSimulation As String = "dynamic-simulation"
        Public Const DrawingImport As String = "drawing-import"
        Public Const AIAssistant As String = "ai-assistant"
        Public Const Depressurization As String = "depressurization"
        Public Const FlareNetwork As String = "flare-network"
        Public Const FireWater As String = "fire-water"
        Public Const ProcessSafety As String = "process-safety"
        Public Const IntegratedProduction As String = "integrated-production"
        Public Const DigitalTwin As String = "digital-twin"
        Public Const OperatorTraining As String = "operator-training"
        Public Const CompoundsData As String = "compounds-data"
        Public Const AuxiliarySystems As String = "auxiliary-systems"

        Private Shared ReadOnly _registered As New Dictionary(Of String, List(Of IWelcomeCardHandler))(StringComparer.OrdinalIgnoreCase)
        Private Shared ReadOnly _scanned As New HashSet(Of Assembly)
        Private Shared ReadOnly _found As New List(Of IWelcomeCardHandler)
        Private Shared ReadOnly _lock As New Object

        Private Sub New()
        End Sub

        ''' <summary>The cards, in the order of the page: by group, and in each group in the order of this list.</summary>
        Public Shared Function Cards() As List(Of WelcomeCard)
            Return New List(Of WelcomeCard) From {
                New WelcomeCard With {.Id = NewSimulation, .Group = WelcomeGroup.Simulate, .Picture = "new-simulation",
                    .Title = L10n.T("New Simulation"),
                    .Description = L10n.T("Choose the compounds, the property package and a typical process, and start from a ready flowsheet.")},
                New WelcomeCard With {.Id = DynamicSimulation, .Group = WelcomeGroup.Simulate, .Picture = "dynamic-simulation",
                    .Title = L10n.T("New Dynamic Simulation"),
                    .Description = L10n.T("Turn a converged steady-state flowsheet into a dynamic model with controllers, events and an integrator.")},
                New WelcomeCard With {.Id = DrawingImport, .Group = WelcomeGroup.Simulate, .Picture = "drawing-import",
                    .Title = L10n.T("From a Drawing or Another Simulator"),
                    .Description = L10n.T("Build the flowsheet from a PFD or a P&ID, or import a simulation made in another simulator.")},
                New WelcomeCard With {.Id = AIAssistant, .Group = WelcomeGroup.Simulate, .Picture = "ai-assistant",
                    .Title = L10n.T("Describe It to the AI Assistant"),
                    .Description = L10n.T("Describe the process in your own words, and the assistant builds the flowsheet.")},
                New WelcomeCard With {.Id = Depressurization, .Group = WelcomeGroup.SafetyRelief, .Picture = "depressurization",
                    .Title = L10n.T("Depressurization Study"),
                    .Description = L10n.T("Follow the pressure and the temperature of a vessel during blowdown, with or without a fire.")},
                New WelcomeCard With {.Id = FlareNetwork, .Group = WelcomeGroup.SafetyRelief, .Picture = "flare-network", .RequiredLevel = 3, .PatreonEdition = True,
                    .Title = L10n.T("Flare Network"),
                    .Description = L10n.T("Rate an existing flare network or design a new one from the relief loads.")},
                New WelcomeCard With {.Id = FireWater, .Group = WelcomeGroup.SafetyRelief, .Picture = "fire-water", .RequiredLevel = 3, .PatreonEdition = True,
                    .Title = L10n.T("Fire Water System"),
                    .Description = L10n.T("Design or check a hydrant, sprinkler, deluge or foam system against the standard of the site.")},
                New WelcomeCard With {.Id = ProcessSafety, .Group = WelcomeGroup.SafetyRelief, .Picture = "process-safety", .RequiredLevel = 2, .PatreonEdition = True,
                    .Title = L10n.T("Process Safety Study"),
                    .Description = L10n.T("Run a HAZOP, a preliminary hazard analysis, a LOPA or a management of change on a flowsheet.")},
                New WelcomeCard With {.Id = AuxiliarySystems, .Group = WelcomeGroup.SafetyRelief, .Picture = "auxiliary-systems", .PatreonEdition = True,
                    .Title = L10n.T("Auxiliary Systems"),
                    .Description = L10n.T("Add the relief, the drains, the effluent treatment and the utilities around a process, each in a plant system of its own.")},
                New WelcomeCard With {.Id = IntegratedProduction, .Group = WelcomeGroup.FlowProduction, .Picture = "integrated-production", .RequiredLevel = 3, .PatreonEdition = True,
                    .Title = L10n.T("Integrated Production"),
                    .Description = L10n.T("Couple the reservoir, the wells and the gathering network up to the inlet of the plant.")},
                New WelcomeCard With {.Id = DigitalTwin, .Group = WelcomeGroup.Operation, .Picture = "digital-twin", .RequiredLevel = 3, .PatreonEdition = True,
                    .Title = L10n.T("Digital Twin"),
                    .Description = L10n.T("Connect a flowsheet to the data of the plant and follow the process as it runs.")},
                New WelcomeCard With {.Id = OperatorTraining, .Group = WelcomeGroup.Operation, .Picture = "operator-training", .RequiredLevel = 3, .PatreonEdition = True,
                    .Title = L10n.T("Operator Training"),
                    .Description = L10n.T("Build an operator training simulator from a dynamic flowsheet, with an HMI and guided exercises.")},
                New WelcomeCard With {.Id = CompoundsData, .Group = WelcomeGroup.Data, .Picture = "compounds-data",
                    .Title = L10n.T("Compounds and Data"),
                    .Description = L10n.T("Create compounds and solids, regress interaction parameters and manage the compound databases.")}
            }
        End Function

        ''' <summary>
        ''' Adds a handler that DWSIM doesn't find by itself, such as one that the interface creates with
        ''' its own state. A handler that is registered here wins over one found in the loaded assemblies.
        ''' </summary>
        Public Shared Sub Register(handler As IWelcomeCardHandler)
            If handler Is Nothing OrElse String.IsNullOrWhiteSpace(handler.CardId) Then Return
            SyncLock _lock
                Dim list As List(Of IWelcomeCardHandler) = Nothing
                If Not _registered.TryGetValue(handler.CardId, list) Then
                    list = New List(Of IWelcomeCardHandler)
                    _registered(handler.CardId) = list
                End If
                list.Add(handler)
            End SyncLock
        End Sub

        ''' <summary>The handler of a card in an interface, or Nothing when the interface doesn't have one.</summary>
        Public Shared Function GetHandler(cardId As String, host As String) As IWelcomeCardHandler
            SyncLock _lock
                Dim list As List(Of IWelcomeCardHandler) = Nothing
                If _registered.TryGetValue(cardId, list) Then
                    For Each h In list
                        If Supports(h, host) Then Return h
                    Next
                End If
                ScanAssemblies()
                For Each h In _found
                    If String.Equals(h.CardId, cardId, StringComparison.OrdinalIgnoreCase) AndAlso Supports(h, host) Then Return h
                Next
            End SyncLock
            Return Nothing
        End Function

        ''' <summary>
        ''' What the welcome screen does with a card. If the interface doesn't have a handler, a card of the
        ''' Patreon Edition asks for it, and the other cards are hidden. If the user's level is below the level of
        ''' the card, the card is locked. The open edition, where the Support layer doesn't give a level,
        ''' doesn't lock anything.
        ''' </summary>
        Public Shared Function GetState(card As WelcomeCard, host As String) As WelcomeCardState
            If GetHandler(card.Id, host) Is Nothing Then
                Return If(card.PatreonEdition, WelcomeCardState.NeedsPatreonEdition, WelcomeCardState.Hidden)
            End If
            If card.RequiredLevel > 0 AndAlso Utility.UserAccessLevel IsNot Nothing AndAlso
               Utility.GetUserAccessLevel() < card.RequiredLevel Then
                Return WelcomeCardState.Locked
            End If
            Return WelcomeCardState.Available
        End Function

        ''' <summary>
        ''' The file of a card picture: &lt;name&gt;@2x when the screen is scaled by more than 125% and that
        ''' file exists, else &lt;name&gt;, as .jpg or .png. Nothing when the picture isn't there.
        ''' </summary>
        Public Shared Function PicturePath(card As WelcomeCard, Optional scale As Double = 1.0) As String
            Dim folder = PicturesFolder()
            If folder Is Nothing OrElse String.IsNullOrWhiteSpace(card.Picture) Then Return Nothing
            If scale > 1.25 Then
                Dim big = PictureFile(folder, card.Picture & "@2x")
                If big IsNot Nothing Then Return big
            End If
            Return PictureFile(folder, card.Picture)
        End Function

        Private Shared Function PictureFile(folder As String, name As String) As String
            For Each ext In {".jpg", ".png"}
                Dim f = Path.Combine(folder, name & ext)
                If File.Exists(f) Then Return f
            Next
            Return Nothing
        End Function

        ''' <summary>
        ''' True when the running installation is the DWSIM Patreon Edition: a membership level is set, or the
        ''' installation carries the Plus content. The welcome screen then shows the full name of the edition.
        ''' </summary>
        Public Shared Function IsPatreonEdition() As Boolean
            Return Utility.UserAccessLevel IsNot Nothing OrElse UpdateCheck.IsPatreonEdition()
        End Function

        ''' <summary>
        ''' The folder of the card pictures: welcome next to the program, or PlatformFiles\Common\welcome in the
        ''' repository when DWSIM runs from a build. Nothing when none is found.
        ''' </summary>
        Public Shared Function PicturesFolder() As String
            Dim baseDir = AppDomain.CurrentDomain.BaseDirectory
            Dim candidates As New List(Of String) From {Path.Combine(baseDir, "welcome")}
            Dim dir = New DirectoryInfo(baseDir)
            While dir IsNot Nothing
                candidates.Add(Path.Combine(dir.FullName, "PlatformFiles", "Common", "welcome"))
                dir = dir.Parent
            End While
            Return candidates.FirstOrDefault(Function(d) Directory.Exists(d))
        End Function

        Private Shared Function Supports(h As IWelcomeCardHandler, host As String) As Boolean
            Try
                Return h.Supports(host)
            Catch
                Return False
            End Try
        End Function

        ''' <summary>Creates the handlers of the assemblies loaded since the last call. Called under the lock.</summary>
        Private Shared Sub ScanAssemblies()
            For Each asm In AppDomain.CurrentDomain.GetAssemblies()
                If _scanned.Contains(asm) Then Continue For
                _scanned.Add(asm)
                If asm.IsDynamic OrElse Not References(asm, GetType(IWelcomeCardHandler).Assembly) Then Continue For
                Dim types As Type()
                Try
                    types = asm.GetTypes()
                Catch ex As ReflectionTypeLoadException
                    types = ex.Types.Where(Function(t) t IsNot Nothing).ToArray()
                Catch
                    Continue For
                End Try
                For Each t In types
                    If Not t.IsPublic OrElse t.IsAbstract OrElse t.IsInterface OrElse Not GetType(IWelcomeCardHandler).IsAssignableFrom(t) Then Continue For
                    If t.GetConstructor(Type.EmptyTypes) Is Nothing Then Continue For
                    Try
                        _found.Add(DirectCast(Activator.CreateInstance(t), IWelcomeCardHandler))
                    Catch
                        'a handler that fails to start doesn't take the welcome screen with it
                    End Try
                Next
            Next
        End Sub

        Private Shared Function References(asm As Assembly, target As Assembly) As Boolean
            If asm Is target Then Return True
            Try
                Dim name = target.GetName().Name
                Return asm.GetReferencedAssemblies().Any(Function(r) String.Equals(r.Name, name, StringComparison.OrdinalIgnoreCase))
            Catch
                Return False
            End Try
        End Function

    End Class

End Namespace
