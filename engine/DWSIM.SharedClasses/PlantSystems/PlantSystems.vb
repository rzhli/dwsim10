Imports DWSIM.Interfaces
Imports DWSIM.Interfaces.Enums.GraphicObjects
Imports DWSIM.Localization
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Converters

Namespace PlantSystems

    ''' <summary>The kind of a plant system. It decides the default name, code and colour, and what the wizard builds.</summary>
    <JsonConverter(GetType(StringEnumConverter))>
    Public Enum PlantSystemKind
        Process
        Relief
        ClosedDrain
        OpenDrain
        StormDrain
        EffluentTreatment
        CoolingWater
        Steam
        FuelGas
        Nitrogen
        InstrumentAir
        FireWater
        Other
    End Enum

    ''' <summary>How the flowsheet and the 3D window show the systems.</summary>
    <JsonConverter(GetType(StringEnumConverter))>
    Public Enum PlantSystemView
        ''' <summary>The systems aren't shown.</summary>
        Off
        ''' <summary>Each object of an auxiliary system has a halo in the colour of its system.</summary>
        Colour
        ''' <summary>One system is shown, and the objects of the other systems are faded.</summary>
        Focus
    End Enum

    ''' <summary>
    ''' A system of the plant: the main process or an auxiliary system (relief, drainage, effluent treatment,
    ''' utilities). An object belongs to a system through <see cref="IGraphicObject.PlantSystem"/>.
    ''' </summary>
    Public Class PlantSystem

        <JsonProperty("id")> Public Property Id As String = ""
        <JsonProperty("kind")> Public Property Kind As PlantSystemKind = PlantSystemKind.Other

        ''' <summary>The name the user gave the system, or an empty string for the default name of its kind.</summary>
        <JsonProperty("name", DefaultValueHandling:=DefaultValueHandling.Ignore)> Public Property Name As String = ""

        ''' <summary>The code that drawing and document numbers carry, or an empty string for the default of its kind.</summary>
        <JsonProperty("code", DefaultValueHandling:=DefaultValueHandling.Ignore)> Public Property Code As String = ""

        ''' <summary>The colour of the system on the flowsheet and in the 3D window (#RRGGBB), or an empty string for the default.</summary>
        <JsonProperty("colour", DefaultValueHandling:=DefaultValueHandling.Ignore)> Public Property Colour As String = ""

        ''' <summary>The name shown to the user: the one the user gave, else the translated default of the kind.</summary>
        <JsonIgnore> Public ReadOnly Property DisplayName As String
            Get
                If Not String.IsNullOrWhiteSpace(Name) Then Return Name
                Return PlantSystemSet.DefaultName(Kind)
            End Get
        End Property

        <JsonIgnore> Public ReadOnly Property DisplayCode As String
            Get
                If Not String.IsNullOrWhiteSpace(Code) Then Return Code
                Return PlantSystemSet.DefaultCode(Kind)
            End Get
        End Property

        <JsonIgnore> Public ReadOnly Property DisplayColour As String
            Get
                If Not String.IsNullOrWhiteSpace(Colour) Then Return Colour
                Return PlantSystemSet.DefaultColour(Kind)
            End Get
        End Property

    End Class

    ''' <summary>A system that DWSIM proposes for an object, and why.</summary>
    Public Class PlantSystemProposal
        Public Property ObjectName As String = ""
        Public Property Kind As PlantSystemKind
        Public Property Reason As String = ""
    End Class

    ''' <summary>
    ''' The systems of the plant, saved with the flowsheet (key <see cref="Key"/>). The main process always exists,
    ''' with the id <see cref="ProcessId"/>; an object whose <see cref="IGraphicObject.PlantSystem"/> is empty, or names
    ''' a system that doesn't exist, belongs to it.
    ''' </summary>
    Public Class PlantSystemSet

        Public Const Key As String = "PlantSystems"
        Public Const ProcessId As String = "process"

        <JsonProperty("v")> Public Property Version As Integer = 1
        <JsonProperty("systems")> Public Property Systems As New List(Of PlantSystem)

        ''' <summary>The plant areas or units the user named, in the order the user gave them.</summary>
        <JsonProperty("areas")> Public Property Areas As New List(Of String)

        ''' <summary>How the flowsheet and the 3D window show the systems.</summary>
        <JsonProperty("view", DefaultValueHandling:=DefaultValueHandling.Ignore)> Public Property View As PlantSystemView = PlantSystemView.Off

        ''' <summary>The system shown when <see cref="View"/> is Focus.</summary>
        <JsonProperty("focus", DefaultValueHandling:=DefaultValueHandling.Ignore)> Public Property Focus As String = ""

        Public Sub New()
        End Sub

#Region "Defaults of each kind"

        Public Shared Function DefaultName(kind As PlantSystemKind) As String
            Select Case kind
                Case PlantSystemKind.Process : Return L10n.T("Main process")
                Case PlantSystemKind.Relief : Return L10n.T("Relief and flare")
                Case PlantSystemKind.ClosedDrain : Return L10n.T("Closed drain")
                Case PlantSystemKind.OpenDrain : Return L10n.T("Open drain")
                Case PlantSystemKind.StormDrain : Return L10n.T("Storm drain")
                Case PlantSystemKind.EffluentTreatment : Return L10n.T("Effluent treatment")
                Case PlantSystemKind.CoolingWater : Return L10n.T("Cooling water")
                Case PlantSystemKind.Steam : Return L10n.T("Steam and condensate")
                Case PlantSystemKind.FuelGas : Return L10n.T("Fuel gas")
                Case PlantSystemKind.Nitrogen : Return L10n.T("Nitrogen")
                Case PlantSystemKind.InstrumentAir : Return L10n.T("Instrument air")
                Case PlantSystemKind.FireWater : Return L10n.T("Fire water")
                Case Else : Return L10n.T("Other system")
            End Select
        End Function

        Public Shared Function DefaultCode(kind As PlantSystemKind) As String
            Select Case kind
                Case PlantSystemKind.Process : Return "PRO"
                Case PlantSystemKind.Relief : Return "REL"
                Case PlantSystemKind.ClosedDrain : Return "CDR"
                Case PlantSystemKind.OpenDrain : Return "ODR"
                Case PlantSystemKind.StormDrain : Return "SDR"
                Case PlantSystemKind.EffluentTreatment : Return "ETP"
                Case PlantSystemKind.CoolingWater : Return "CWS"
                Case PlantSystemKind.Steam : Return "STM"
                Case PlantSystemKind.FuelGas : Return "FGS"
                Case PlantSystemKind.Nitrogen : Return "NIT"
                Case PlantSystemKind.InstrumentAir : Return "IAS"
                Case PlantSystemKind.FireWater : Return "FWS"
                Case Else : Return "OTH"
            End Select
        End Function

        Public Shared Function DefaultColour(kind As PlantSystemKind) As String
            Select Case kind
                Case PlantSystemKind.Process : Return "#495057"
                Case PlantSystemKind.Relief : Return "#E8590C"
                Case PlantSystemKind.ClosedDrain : Return "#7048E8"
                Case PlantSystemKind.OpenDrain : Return "#9C36B5"
                Case PlantSystemKind.StormDrain : Return "#1C7ED6"
                Case PlantSystemKind.EffluentTreatment : Return "#2B8A3E"
                Case PlantSystemKind.CoolingWater : Return "#1098AD"
                Case PlantSystemKind.Steam : Return "#A61E4D"
                Case PlantSystemKind.FuelGas : Return "#E67700"
                Case PlantSystemKind.Nitrogen : Return "#5C940D"
                Case PlantSystemKind.InstrumentAir : Return "#364FC7"
                Case PlantSystemKind.FireWater : Return "#E03131"
                Case Else : Return "#868E96"
            End Select
        End Function

#End Region

#Region "Load and save"

        Private Shared Function Props(fs As IFlowsheet) As IDictionary(Of String, Object)
            If fs Is Nothing Then Return Nothing
            Return TryCast(fs.ExtraProperties, IDictionary(Of String, Object))
        End Function

        ''' <summary>The systems saved with the flowsheet, with the main process first; a flowsheet without any gets the main process only.</summary>
        Public Shared Function Load(fs As IFlowsheet) As PlantSystemSet
            Dim result As PlantSystemSet = Nothing
            Dim p = Props(fs)
            Dim value As Object = Nothing
            If p IsNot Nothing AndAlso p.TryGetValue(Key, value) AndAlso value IsNot Nothing Then
                Try
                    result = JsonConvert.DeserializeObject(Of PlantSystemSet)(value.ToString())
                Catch ex As Exception
                    result = Nothing
                End Try
            End If
            If result Is Nothing Then result = New PlantSystemSet()
            result.Normalize()
            Return result
        End Function

        ''' <summary>Saves the systems with the flowsheet.</summary>
        Public Shared Sub Save(fs As IFlowsheet, systems As PlantSystemSet)
            Dim p = Props(fs)
            If p Is Nothing Then Return
            If systems Is Nothing Then
                p.Remove(Key)
            Else
                systems.Normalize()
                p(Key) = JsonConvert.SerializeObject(systems)
            End If
        End Sub

        ''' <summary>Loads the systems, applies a change and saves them back. Gives the systems as saved.</summary>
        Public Shared Function Change(fs As IFlowsheet, action As Action(Of PlantSystemSet)) As PlantSystemSet
            Dim s = Load(fs)
            action(s)
            Save(fs, s)
            Return s
        End Function

        ''' <summary>The number of simulation objects of each system, by id.</summary>
        Public Function CountMembers(fs As IFlowsheet) As Dictionary(Of String, Integer)
            Dim result As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            For Each s In Systems
                result(s.Id) = 0
            Next
            If fs Is Nothing Then Return result
            For Each o In fs.SimulationObjects.Values
                If o.GraphicObject Is Nothing Then Continue For
                Dim id = SystemIdOf(o.GraphicObject)
                result(id) = result(id) + 1
            Next
            Return result
        End Function

        ''' <summary>Puts the main process first, drops empty and repeated ids, and fills missing lists.</summary>
        Public Sub Normalize()
            If Systems Is Nothing Then Systems = New List(Of PlantSystem)
            If Areas Is Nothing Then Areas = New List(Of String)
            Dim seen As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Dim kept As New List(Of PlantSystem)
            For Each s In Systems
                If s Is Nothing OrElse String.IsNullOrWhiteSpace(s.Id) OrElse Not seen.Add(s.Id) Then Continue For
                kept.Add(s)
            Next
            Dim main = kept.FirstOrDefault(Function(s) s.Id.Equals(ProcessId, StringComparison.OrdinalIgnoreCase))
            If main Is Nothing Then
                main = New PlantSystem With {.Id = ProcessId, .Kind = PlantSystemKind.Process}
            Else
                kept.Remove(main)
                main.Id = ProcessId
                main.Kind = PlantSystemKind.Process
            End If
            kept.Insert(0, main)
            Systems = kept
            Areas = Areas.Where(Function(a) Not String.IsNullOrWhiteSpace(a)).Select(Function(a) a.Trim()).
                Distinct(StringComparer.OrdinalIgnoreCase).ToList()
        End Sub

#End Region

#Region "Systems"

        ''' <summary>The system with this id, or Nothing.</summary>
        Public Function Find(id As String) As PlantSystem
            If String.IsNullOrWhiteSpace(id) Then id = ProcessId
            Return Systems.FirstOrDefault(Function(s) s.Id.Equals(id, StringComparison.OrdinalIgnoreCase))
        End Function

        ''' <summary>The first system of this kind, or Nothing.</summary>
        Public Function FindKind(kind As PlantSystemKind) As PlantSystem
            Return Systems.FirstOrDefault(Function(s) s.Kind = kind)
        End Function

        ''' <summary>
        ''' Adds a system of this kind and gives it. Its id is the kind in lower case, followed by a number when the
        ''' plant already has a system of the kind (two cooling water systems: "coolingwater" and "coolingwater-2").
        ''' </summary>
        Public Function Add(kind As PlantSystemKind, Optional name As String = "", Optional code As String = "") As PlantSystem
            If kind = PlantSystemKind.Process Then Return Find(ProcessId)
            Dim baseId = kind.ToString().ToLowerInvariant()
            Dim id = baseId
            Dim n = 2
            While Find(id) IsNot Nothing
                id = baseId & "-" & n
                n += 1
            End While
            Dim s As New PlantSystem With {.Id = id, .Kind = kind, .Name = If(name, ""), .Code = If(code, "")}
            Systems.Add(s)
            Return s
        End Function

        ''' <summary>The first system of this kind, added when the plant doesn't have one.</summary>
        Public Function Ensure(kind As PlantSystemKind) As PlantSystem
            Dim s = FindKind(kind)
            If s IsNot Nothing Then Return s
            Return Add(kind)
        End Function

        ''' <summary>
        ''' Removes a system. Its objects go back to the main process. The main process can't be removed. Gives True
        ''' when the system existed.
        ''' </summary>
        Public Function Remove(fs As IFlowsheet, id As String) As Boolean
            Dim s = Find(id)
            If s Is Nothing OrElse s.Id = ProcessId Then Return False
            If fs IsNot Nothing Then
                For Each g In Graphics(fs)
                    If s.Id.Equals(If(g.PlantSystem, ""), StringComparison.OrdinalIgnoreCase) Then g.PlantSystem = ""
                Next
            End If
            Systems.Remove(s)
            Return True
        End Function

#End Region

#Region "Membership"

        Private Shared Function Graphics(fs As IFlowsheet) As IEnumerable(Of IGraphicObject)
            If fs Is Nothing OrElse fs.SimulationObjects Is Nothing Then Return Enumerable.Empty(Of IGraphicObject)()
            Return fs.SimulationObjects.Values.Select(Function(o) o.GraphicObject).Where(Function(g) g IsNot Nothing).ToList()
        End Function

        ''' <summary>The id of the system the object belongs to: its own when that system exists, else the main process.</summary>
        Public Function SystemIdOf(g As IGraphicObject) As String
            If g Is Nothing Then Return ProcessId
            Dim s = Find(g.PlantSystem)
            Return If(s Is Nothing, ProcessId, s.Id)
        End Function

        Public Function SystemOf(g As IGraphicObject) As PlantSystem
            Return Find(SystemIdOf(g))
        End Function

        ''' <summary>The simulation objects (unit operations and streams) of a system, in the order of the flowsheet.</summary>
        Public Function Members(fs As IFlowsheet, id As String) As List(Of ISimulationObject)
            Dim s = Find(id)
            If s Is Nothing OrElse fs Is Nothing Then Return New List(Of ISimulationObject)
            Return fs.SimulationObjects.Values.Where(Function(o) o.GraphicObject IsNot Nothing AndAlso
                                                      SystemIdOf(o.GraphicObject).Equals(s.Id, StringComparison.OrdinalIgnoreCase)).ToList()
        End Function

        ''' <summary>
        ''' Puts objects (by name or tag) in a system. The main process is stored as an empty string, so that a
        ''' flowsheet that doesn't use systems doesn't change. Gives the number of objects found.
        ''' </summary>
        Public Function Assign(fs As IFlowsheet, objects As IEnumerable(Of String), id As String) As Integer
            Dim s = Find(id)
            If s Is Nothing Then Throw New ArgumentException(L10n.T("The plant doesn't have a system with the id {0}.", id))
            Dim count = 0
            For Each item In objects
                Dim o = FindObject(fs, item)
                If o Is Nothing OrElse o.GraphicObject Is Nothing Then Continue For
                o.GraphicObject.PlantSystem = If(s.Id = ProcessId, "", s.Id)
                count += 1
            Next
            Return count
        End Function

        ''' <summary>Sets the area or unit of objects (by name or tag), and adds the area to the list. Gives the number of objects found.</summary>
        Public Function SetArea(fs As IFlowsheet, objects As IEnumerable(Of String), area As String) As Integer
            area = If(area, "").Trim()
            If area <> "" AndAlso Not Areas.Contains(area, StringComparer.OrdinalIgnoreCase) Then Areas.Add(area)
            Dim count = 0
            For Each item In objects
                Dim o = FindObject(fs, item)
                If o Is Nothing OrElse o.GraphicObject Is Nothing Then Continue For
                o.GraphicObject.PlantArea = area
                count += 1
            Next
            Return count
        End Function

        ''' <summary>The object with this name (id) or tag, or Nothing.</summary>
        Public Shared Function FindObject(fs As IFlowsheet, key As String) As ISimulationObject
            If fs Is Nothing OrElse String.IsNullOrEmpty(key) Then Return Nothing
            Dim o As ISimulationObject = Nothing
            If fs.SimulationObjects.TryGetValue(key, o) Then Return o
            Return fs.SimulationObjects.Values.FirstOrDefault(Function(x) x.GraphicObject IsNot Nothing AndAlso
                                                               String.Equals(x.GraphicObject.Tag, key, StringComparison.OrdinalIgnoreCase))
        End Function

#End Region

#Region "Proposals"

        Private Const CasWater As String = "7732-18-5"
        Private Const CasNitrogen As String = "7727-37-9"

        ''' <summary>
        ''' Proposes a system for the objects that DWSIM recognises and that are still in the main process. The rules:
        ''' <list type="bullet">
        ''' <item>pipe networks tagged RELIEF-NET or FLARE, and flares, go to relief and flare;</item>
        ''' <item>the pipe network tagged FW-NET goes to fire water;</item>
        ''' <item>the wastewater blocks go to effluent treatment, when the flowsheet also has other unit operations (in a
        ''' wastewater plant they are the main process);</item>
        ''' <item>the outlet of a pressure relief valve goes to relief and flare (the valve stays with the equipment it protects);</item>
        ''' <item>a stream of pure water vapour goes to steam, and a stream of pure nitrogen goes to nitrogen;</item>
        ''' <item>a stream between two objects of the same auxiliary system, or between one of them and nothing, goes with them.</item>
        ''' </list>
        ''' Objects the user already put in a system aren't proposed again.
        ''' </summary>
        Public Function Propose(fs As IFlowsheet) As List(Of PlantSystemProposal)
            Dim result As New List(Of PlantSystemProposal)
            If fs Is Nothing Then Return result
            Dim objs = fs.SimulationObjects.Values.Where(Function(o) o.GraphicObject IsNot Nothing).ToList()
            ' what each object will be: its own system's kind, or the proposal
            Dim kindOf As New Dictionary(Of String, PlantSystemKind)
            For Each o In objs
                kindOf(o.Name) = SystemOf(o.GraphicObject).Kind
            Next
            Dim free = Function(o As ISimulationObject) SystemIdOf(o.GraphicObject) = ProcessId
            Dim addProposal = Sub(o As ISimulationObject, kind As PlantSystemKind, reason As String)
                              If Not free(o) OrElse result.Any(Function(r) r.ObjectName = o.Name) Then Return
                              result.Add(New PlantSystemProposal With {.ObjectName = o.Name, .Kind = kind, .Reason = reason})
                              kindOf(o.Name) = kind
                          End Sub

            Dim isWastewater = Function(o As ISimulationObject) As Boolean
                                   Dim ns = o.GetType().Namespace
                                   Return ns IsNot Nothing AndAlso ns.StartsWith("DWSIM.UnitOperations.Wastewater", StringComparison.Ordinal)
                               End Function
            Dim unitOps = objs.Where(Function(o) Not IsStream(o) AndAlso Not IsHelper(o)).ToList()
            Dim otherOps = unitOps.Any(Function(o) Not isWastewater(o))

            For Each o In unitOps
                Dim typeName = o.GetType().Name
                Dim tag = If(o.GraphicObject.Tag, "")
                If typeName = "PipeNetworkUnitOperation" Then
                    If tag.Equals("RELIEF-NET", StringComparison.OrdinalIgnoreCase) OrElse tag.Equals("FLARE", StringComparison.OrdinalIgnoreCase) Then
                        addProposal(o, PlantSystemKind.Relief, L10n.T("It is the relief and flare network."))
                    ElseIf tag.Equals("FW-NET", StringComparison.OrdinalIgnoreCase) Then
                        addProposal(o, PlantSystemKind.FireWater, L10n.T("It is the fire water network."))
                    End If
                ElseIf isWastewater(o) AndAlso otherOps Then
                    addProposal(o, PlantSystemKind.EffluentTreatment, L10n.T("It is a wastewater treatment block."))
                ElseIf typeName.IndexOf("Flare", StringComparison.OrdinalIgnoreCase) >= 0 AndAlso Not isWastewater(o) Then
                    addProposal(o, PlantSystemKind.Relief, L10n.T("It is a flare."))
                End If
            Next

            For Each o In objs.Where(Function(x) IsStream(x))
                Dim src = Upstream(o.GraphicObject)
                If src IsNot Nothing AndAlso src.Owner IsNot Nothing AndAlso src.Owner.GetType().Name = "ReliefValve" Then
                    addProposal(o, PlantSystemKind.Relief, L10n.T("It leaves the relief valve {0}.", src.Tag))
                    Continue For
                End If
                Dim ms = TryCast(o, IMaterialStream)
                If ms Is Nothing Then Continue For
                Dim cas = MainCompound(ms)
                If cas = CasWater AndAlso VapourFraction(ms) > 0.999 Then
                    addProposal(o, PlantSystemKind.Steam, L10n.T("It is pure water vapour."))
                ElseIf cas = CasNitrogen Then
                    addProposal(o, PlantSystemKind.Nitrogen, L10n.T("It is pure nitrogen."))
                End If
            Next

            ' streams follow the auxiliary objects they connect
            For Each o In objs.Where(Function(x) IsStream(x) AndAlso free(x) AndAlso Not result.Any(Function(r) r.ObjectName = x.Name))
                Dim a = Upstream(o.GraphicObject)
                Dim b = Downstream(o.GraphicObject)
                Dim ka = If(a IsNot Nothing AndAlso a.Owner IsNot Nothing AndAlso kindOf.ContainsKey(a.Owner.Name), CType(kindOf(a.Owner.Name), PlantSystemKind?), Nothing)
                Dim kb = If(b IsNot Nothing AndAlso b.Owner IsNot Nothing AndAlso kindOf.ContainsKey(b.Owner.Name), CType(kindOf(b.Owner.Name), PlantSystemKind?), Nothing)
                Dim kind As PlantSystemKind? = Nothing
                If ka.HasValue AndAlso kb.HasValue Then
                    If ka.Value = kb.Value Then kind = ka
                ElseIf ka.HasValue Then
                    kind = ka
                ElseIf kb.HasValue Then
                    kind = kb
                End If
                If kind.HasValue AndAlso kind.Value <> PlantSystemKind.Process Then
                    addProposal(o, kind.Value, L10n.T("It connects objects of the same system."))
                End If
            Next

            Return result
        End Function

        ''' <summary>
        ''' Applies proposals: adds the systems they need (the first system of each kind) and puts the objects in them.
        ''' Gives the number of objects that changed.
        ''' </summary>
        Public Function Apply(fs As IFlowsheet, proposals As IEnumerable(Of PlantSystemProposal)) As Integer
            Dim count = 0
            For Each p In proposals
                Dim s = Ensure(p.Kind)
                count += Assign(fs, {p.ObjectName}, s.Id)
            Next
            Return count
        End Function

        Private Shared Function IsStream(o As ISimulationObject) As Boolean
            Dim t = o.GraphicObject.ObjectType
            Return t = ObjectType.MaterialStream OrElse t = ObjectType.EnergyStream
        End Function

        ''' <summary>Logical blocks and drawing helpers: they aren't equipment, so they don't count as unit operations of a process.</summary>
        Private Shared Function IsHelper(o As ISimulationObject) As Boolean
            Select Case o.GraphicObject.ObjectType
                Case ObjectType.OT_Adjust, ObjectType.OT_Spec, ObjectType.OT_Recycle, ObjectType.OT_EnergyRecycle,
                     ObjectType.NodeIn, ObjectType.NodeOut, ObjectType.NodeEn, ObjectType.Controller_PID, ObjectType.Input,
                     ObjectType.Switch, ObjectType.AnalogGauge, ObjectType.DigitalGauge, ObjectType.LevelGauge
                    Return True
            End Select
            Return False
        End Function

        ''' <summary>The object a stream comes from, or Nothing.</summary>
        Public Shared Function Upstream(stream As IGraphicObject) As IGraphicObject
            If stream?.InputConnectors Is Nothing Then Return Nothing
            Dim cp = stream.InputConnectors.FirstOrDefault(Function(c) c.IsAttached AndAlso c.AttachedConnector IsNot Nothing)
            Return cp?.AttachedConnector.AttachedFrom
        End Function

        ''' <summary>The object a stream goes to, or Nothing.</summary>
        Public Shared Function Downstream(stream As IGraphicObject) As IGraphicObject
            If stream?.OutputConnectors Is Nothing Then Return Nothing
            Dim cp = stream.OutputConnectors.FirstOrDefault(Function(c) c.IsAttached AndAlso c.AttachedConnector IsNot Nothing)
            Return cp?.AttachedConnector.AttachedTo
        End Function

        ''' <summary>The CAS number of the compound that is more than 99.9 % (mole) of the stream, or an empty string.</summary>
        Private Shared Function MainCompound(ms As IMaterialStream) As String
            Try
                Dim ph = ms.Phases(0)
                For Each c In ph.Compounds.Values
                    If c.MoleFraction.GetValueOrDefault() > 0.999 Then Return If(c.ConstantProperties?.CAS_Number, "").Trim()
                Next
            Catch ex As Exception
            End Try
            Return ""
        End Function

        Private Shared Function VapourFraction(ms As IMaterialStream) As Double
            Try
                Return ms.Phases(2).Properties.molarfraction.GetValueOrDefault()
            Catch ex As Exception
                Return 0
            End Try
        End Function

#End Region

    End Class

End Namespace
