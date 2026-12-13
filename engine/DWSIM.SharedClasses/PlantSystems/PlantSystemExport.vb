Imports System.IO
Imports System.IO.Compression
Imports System.Xml.Linq
Imports DWSIM.Interfaces
Imports DWSIM.Interfaces.Enums.GraphicObjects

Namespace PlantSystems

    ''' <summary>
    ''' Writes one plant system to a simulation file of its own: the objects of the system and the streams that cross
    ''' its boundary, with the compounds, property packages and settings of the flowsheet. The streams at the
    ''' boundary keep their conditions, so the system opens as a flowsheet with its own feeds and products.
    ''' </summary>
    Public Class PlantSystemExport

        ''' <summary>The names of the objects the file of a system holds: its members and the streams that touch them.</summary>
        Public Shared Function ObjectsOf(fs As IFlowsheet, id As String) As HashSet(Of String)
            Dim set1 = PlantSystemSet.Load(fs)
            Dim result As New HashSet(Of String)(StringComparer.Ordinal)
            Dim members = set1.Members(fs, id)
            For Each o In members
                result.Add(o.Name)
            Next
            For Each o In fs.SimulationObjects.Values
                Dim g = o.GraphicObject
                If g Is Nothing Then Continue For
                If g.ObjectType <> ObjectType.MaterialStream AndAlso g.ObjectType <> ObjectType.EnergyStream Then Continue For
                Dim a = PlantSystemSet.Upstream(g)
                Dim b = PlantSystemSet.Downstream(g)
                If (a IsNot Nothing AndAlso result.Contains(a.Name)) OrElse (b IsNot Nothing AndAlso result.Contains(b.Name)) Then result.Add(o.Name)
            Next
            Return result
        End Function

        ''' <summary>
        ''' Writes the system with the id to <paramref name="path"/> (.dwxmz compressed, otherwise plain XML) and gives the
        ''' number of objects written. Drawing objects that belong to no simulation object (texts, tables, pictures) stay
        ''' out.
        ''' </summary>
        Public Shared Function ToFile(fs As IFlowsheet, id As String, path As String) As Integer
            Dim set1 = PlantSystemSet.Load(fs)
            If set1.Find(id) Is Nothing Then Throw New ArgumentException(Localization.L10n.T("The plant doesn't have a system with the id {0}.", id))
            Dim keep = ObjectsOf(fs, id)
            Dim doc = fs.SaveToXML()
            Dim root = doc.Element("DWSIM_Simulation_Data")
            For Each container In {"SimulationObjects", "GraphicObjects"}
                Dim el = root.Element(container)
                If el Is Nothing Then Continue For
                For Each x In el.Elements().ToList()
                    Dim name = x.Element("Name")?.Value
                    If name Is Nothing OrElse Not keep.Contains(name) Then x.Remove()
                Next
            Next
            If String.Equals(IO.Path.GetExtension(path), ".dwxmz", StringComparison.OrdinalIgnoreCase) Then
                If File.Exists(path) Then File.Delete(path)
                Using zip = ZipFile.Open(path, ZipArchiveMode.Create)
                    Dim entry = zip.CreateEntry(IO.Path.GetFileNameWithoutExtension(path) & ".xml", CompressionLevel.Optimal)
                    Using s = entry.Open()
                        doc.Save(s)
                    End Using
                End Using
            Else
                doc.Save(path)
            End If
            Return keep.Count
        End Function

    End Class

End Namespace
