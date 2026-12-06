Imports System.IO
Imports DWSIM.Localization
Imports Newtonsoft.Json.Linq

Namespace Welcome

    ''' <summary>The kinds of study that the Examples and cases page filters by.</summary>
    Public NotInheritable Class StudyType

        Public Const SteadyState As String = "steady-state"
        Public Const Dynamic As String = "dynamic"
        Public Const Safety As String = "safety"
        Public Const Flow As String = "flow"
        Public Const ThermoData As String = "thermo-data"

        Public Shared ReadOnly Order As String() = {SteadyState, Dynamic, Safety, Flow, ThermoData}

        Private Sub New()
        End Sub

        ''' <summary>The name of a kind of study, in the language of the interface.</summary>
        Public Shared Function Title(study As String) As String
            Select Case study
                Case SteadyState : Return L10n.T("Steady State")
                Case Dynamic : Return L10n.T("Dynamic")
                Case Safety : Return L10n.T("Safety and Relief")
                Case Flow : Return L10n.T("Flow and Production")
                Case ThermoData : Return L10n.T("Thermodynamics and Data")
                Case Else : Return study
            End Select
        End Function

    End Class

    ''' <summary>The industry and the kind of study of a sample or of a case of the Case Library.</summary>
    Public Class ExampleInfo

        ''' <summary>A <see cref="PaletteIndustry"/> name, or empty for a general example, which shows under every industry.</summary>
        Public Property Industry As String = ""

        ''' <summary>A <see cref="StudyType"/> value.</summary>
        Public Property Study As String = StudyType.SteadyState

        ''' <summary>True when the example belongs to the industry, or when it is general.</summary>
        Public Function IsIn(industry As String) As Boolean
            Return String.IsNullOrEmpty(Me.Industry) OrElse String.Equals(Me.Industry, industry, StringComparison.OrdinalIgnoreCase)
        End Function

    End Class

    ''' <summary>
    ''' Reads examples-index.json of the samples folder, which gives the industry and the kind of study of each
    ''' sample and Case Library case. If a case isn't in the index yet (a case that was added to the library
    ''' after this DWSIM was released), the index of its category folder applies.
    ''' </summary>
    Public NotInheritable Class WelcomeExamples

        Public Const IndexFileName As String = "examples-index.json"

        ''' <summary>The files of the samples folder that the page lists.</summary>
        Public Shared ReadOnly ListedExtensions As String() = {".dwxmz", ".dwxml", ".dwdep", ".dwrsd"}

        Private Shared _index As JObject
        Private Shared _indexFolder As String
        Private Shared ReadOnly _lock As New Object

        Private Sub New()
        End Sub

        ''' <summary>The samples folder the page reads. When it isn't set, the page uses the folder that
        ''' <see cref="ProcessCatalog.ProcessExamples.FindSamplesDirectory"/> finds.</summary>
        Public Shared Property SamplesFolder As String

        Private Shared Function CurrentFolder() As String
            Return If(SamplesFolder, ProcessCatalog.ProcessExamples.FindSamplesDirectory())
        End Function

        ''' <summary>The files of the samples folder that the page lists, sorted by name. Empty when the folder isn't found.</summary>
        Public Shared Function ListSamples() As List(Of String)
            Dim folder = CurrentFolder()
            If folder Is Nothing Then Return New List(Of String)
            Dim hidden = New HashSet(Of String)(HiddenFiles(folder), StringComparer.OrdinalIgnoreCase)
            Return Directory.GetFiles(folder) _
                .Where(Function(f) ListedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()) AndAlso Not hidden.Contains(Path.GetFileName(f))) _
                .OrderBy(Function(f) Path.GetFileName(f), StringComparer.CurrentCultureIgnoreCase).ToList()
        End Function

        ''' <summary>The industry and the kind of study of a sample, by its file name. A sample that the index
        ''' doesn't list is general, and its kind of study comes from the extension.</summary>
        Public Shared Function ForSample(fileName As String) As ExampleInfo
            Dim name = Path.GetFileName(fileName)
            Dim entry = TryCast(Index(CurrentFolder())?("samples")?(name), JObject)
            If entry IsNot Nothing Then Return Parse(entry)
            Select Case Path.GetExtension(name).ToLowerInvariant()
                Case ".dwdep" : Return New ExampleInfo With {.Study = StudyType.Safety}
                Case ".dwrsd" : Return New ExampleInfo With {.Study = StudyType.ThermoData}
                Case Else : Return New ExampleInfo
            End Select
        End Function

        ''' <summary>The industry and the kind of study of a case of the Case Library, by its path in the library
        ''' ("cases/&lt;category&gt;/&lt;case&gt;/&lt;file&gt;").</summary>
        Public Shared Function ForCase(casePath As String) As ExampleInfo
            Dim parts = If(casePath, "").Replace("\"c, "/"c).Split("/"c)
            If parts.Length < 3 Then Return New ExampleInfo
            Dim idx = Index(CurrentFolder())
            Dim entry = TryCast(idx?("cases")?(parts(1) & "/" & parts(2)), JObject)
            If entry Is Nothing Then entry = TryCast(idx?("categories")?(parts(1)), JObject)
            Return If(entry IsNot Nothing, Parse(entry), New ExampleInfo)
        End Function

        ''' <summary>The simulation that a depressurization case (.dwdep) opens with: the .dwxml of the same name
        ''' in the same folder. Nothing when it isn't there.</summary>
        Public Shared Function DepressurizationFlowsheet(dwdepPath As String) As String
            If String.IsNullOrEmpty(dwdepPath) Then Return Nothing
            Dim sim = Path.ChangeExtension(dwdepPath, ".dwxml")
            Return If(File.Exists(sim), sim, Nothing)
        End Function

        ''' <summary>Forgets the index that was read, so that the next call reads the file again.</summary>
        Public Shared Sub Reload()
            SyncLock _lock
                _index = Nothing
                _indexFolder = Nothing
            End SyncLock
        End Sub

        Private Shared Function HiddenFiles(folder As String) As IEnumerable(Of String)
            Dim list = TryCast(Index(folder)?("hidden"), JArray)
            If list Is Nothing Then Return Enumerable.Empty(Of String)()
            Return list.Select(Function(t) t.ToString())
        End Function

        Private Shared Function Parse(entry As JObject) As ExampleInfo
            Return New ExampleInfo With {
                .Industry = PaletteIndustry.Normalize(If(entry("industry")?.ToString(), "")),
                .Study = If(entry("study")?.ToString(), StudyType.SteadyState)
            }
        End Function

        Private Shared Function Index(folder As String) As JObject
            If folder Is Nothing Then Return Nothing
            SyncLock _lock
                If _index IsNot Nothing AndAlso String.Equals(_indexFolder, folder, StringComparison.OrdinalIgnoreCase) Then Return _index
                _indexFolder = folder
                _index = New JObject
                Try
                    Dim indexFile = Path.Combine(folder, IndexFileName)
                    If File.Exists(indexFile) Then _index = JObject.Parse(File.ReadAllText(indexFile))
                Catch
                    'a broken index leaves every example general, and the page still lists them
                End Try
                Return _index
            End SyncLock
        End Function

    End Class

End Namespace
