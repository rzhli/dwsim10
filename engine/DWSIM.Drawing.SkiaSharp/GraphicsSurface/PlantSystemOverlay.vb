Imports DWSIM.Interfaces
Imports DWSIM.Interfaces.Enums.GraphicObjects
Imports DWSIM.Drawing.SkiaSharp.GraphicObjects
Imports DWSIM.SharedClasses.PlantSystems

''' <summary>
''' How the flowsheet shows the plant systems (see <see cref="PlantSystemSet.View"/>): a halo in the colour of its
''' system around each object of an auxiliary system, or the objects of the other systems faded when one system is
''' shown. The systems are read from the flowsheet once and kept until their saved text changes.
''' </summary>
Public Class PlantSystemOverlay

    Private Class Entry
        Public Text As String
        Public Systems As PlantSystemSet
    End Class

    Private Shared ReadOnly Cache As New Runtime.CompilerServices.ConditionalWeakTable(Of IFlowsheet, Entry)

    ''' <summary>The systems of the flowsheet, or Nothing when it doesn't have any.</summary>
    Public Shared Function SystemsOf(flowsheet As IFlowsheet) As PlantSystemSet
        If flowsheet Is Nothing Then Return Nothing
        Dim props = TryCast(flowsheet.ExtraProperties, IDictionary(Of String, Object))
        Dim value As Object = Nothing
        If props Is Nothing OrElse Not props.TryGetValue(PlantSystemSet.Key, value) OrElse value Is Nothing Then Return Nothing
        Dim text = value.ToString()
        Dim e As Entry = Nothing
        SyncLock Cache
            If Not Cache.TryGetValue(flowsheet, e) Then
                e = New Entry()
                Cache.Add(flowsheet, e)
            End If
            If Not String.Equals(e.Text, text, StringComparison.Ordinal) Then
                e.Text = text
                e.Systems = PlantSystemSet.Load(flowsheet)
            End If
        End SyncLock
        Return e.Systems
    End Function

    ''' <summary>The way the flowsheet shows its systems.</summary>
    Public Shared Function ViewOf(flowsheet As IFlowsheet) As PlantSystemView
        Dim s = SystemsOf(flowsheet)
        If s Is Nothing Then Return PlantSystemView.Off
        If s.View = PlantSystemView.Focus AndAlso s.Find(s.Focus) Is Nothing Then Return PlantSystemView.Off
        Return s.View
    End Function

    ''' <summary>Whether an object takes part in the systems (connectors, rectangles, tables and text don't).</summary>
    Public Shared Function Counts(g As IGraphicObject) As Boolean
        If g Is Nothing OrElse TypeOf g Is ConnectorGraphic Then Return False
        If g.Owner Is Nothing Then Return False
        Return True
    End Function

    ''' <summary>The colour of the halo of an object, or Nothing when it doesn't have one.</summary>
    Public Shared Function HaloOf(flowsheet As IFlowsheet, g As IGraphicObject) As SKColor?
        Dim view = ViewOf(flowsheet)
        If view = PlantSystemView.Off OrElse Not Counts(g) Then Return Nothing
        Dim s = SystemsOf(flowsheet)
        Dim sys = s.SystemOf(g)
        If sys Is Nothing Then Return Nothing
        If view = PlantSystemView.Colour AndAlso sys.Id = PlantSystemSet.ProcessId Then Return Nothing
        If view = PlantSystemView.Focus AndAlso Not sys.Id.Equals(s.Focus, StringComparison.OrdinalIgnoreCase) Then Return Nothing
        Return ParseColour(sys.DisplayColour)
    End Function

    ''' <summary>Whether an object is faded: one system is shown and the object belongs to another.</summary>
    Public Shared Function IsFaded(flowsheet As IFlowsheet, g As IGraphicObject) As Boolean
        If ViewOf(flowsheet) <> PlantSystemView.Focus Then Return False
        Dim s = SystemsOf(flowsheet)
        If TypeOf g Is ConnectorGraphic Then
            Dim c = DirectCast(g, ConnectorGraphic)
            Return (c.AttachedFrom Is Nothing OrElse IsFaded(flowsheet, c.AttachedFrom)) AndAlso
                   (c.AttachedTo Is Nothing OrElse IsFaded(flowsheet, c.AttachedTo))
        End If
        If Not Counts(g) Then Return False
        Return Not s.SystemIdOf(g).Equals(s.Focus, StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>A "#RRGGBB" colour, or grey when the text isn't one.</summary>
    Public Shared Function ParseColour(text As String) As SKColor
        Dim c As SKColor
        If Not String.IsNullOrWhiteSpace(text) AndAlso SKColor.TryParse(text.Trim(), c) Then Return c
        Return SKColors.Gray
    End Function

    ''' <summary>Draws the halo of an object behind it, turned with it.</summary>
    Public Shared Sub DrawHalo(canvas As SKCanvas, g As GraphicObject, colour As SKColor)
        Using fill As New SKPaint With {.Color = colour.WithAlpha(55), .IsAntialias = GlobalSettings.Settings.DrawingAntiAlias, .IsStroke = False}
            Using stroke As New SKPaint With {.Color = colour.WithAlpha(210), .IsAntialias = GlobalSettings.Settings.DrawingAntiAlias, .IsStroke = True, .StrokeWidth = 2.5F}
                Dim r = New SKRect(g.X - 7, g.Y - 7, g.X + g.Width + 7, g.Y + g.Height + 7)
                canvas.Save()
                If g.Rotation <> 0 Then canvas.RotateDegrees(g.Rotation, g.X + g.Width / 2, g.Y + g.Height / 2)
                canvas.DrawRoundRect(r, 6, 6, fill)
                canvas.DrawRoundRect(r, 6, 6, stroke)
                canvas.Restore()
            End Using
        End Using
    End Sub

    ''' <summary>
    ''' The legend of the systems, at the bottom right of the view in screen pixels: each system that has objects, with
    ''' its colour, code and name. When one system is shown, only that one.
    ''' </summary>
    Public Shared Sub DrawLegend(canvas As SKCanvas, flowsheet As IFlowsheet, viewWidth As Single, viewHeight As Single,
                                 darkMode As Boolean, typeface As SKTypeface, Optional scale As Single = 1.0F)

        Dim view = ViewOf(flowsheet)
        If view = PlantSystemView.Off Then Return
        Dim s = SystemsOf(flowsheet)
        If scale <= 0 OrElse Single.IsNaN(scale) Then scale = 1.0F

        Dim used As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each o In flowsheet.SimulationObjects.Values
            If o.GraphicObject IsNot Nothing Then used.Add(s.SystemIdOf(o.GraphicObject))
        Next
        Dim rows = s.Systems.Where(Function(x) used.Contains(x.Id) AndAlso
                                        (If(view = PlantSystemView.Focus, x.Id.Equals(s.Focus, StringComparison.OrdinalIgnoreCase),
                                            x.Id <> PlantSystemSet.ProcessId))).ToList()
        If rows.Count = 0 Then Return

        Const margin As Single = 14
        Const pad As Single = 8
        Const rowHeight As Single = 19

        Dim textColor = If(darkMode, SKColors.WhiteSmoke, SKColors.Black)
        Dim boxColor = If(darkMode, New SKColor(30, 30, 30, 220), New SKColor(255, 255, 255, 220))

        Using textPaint As New SKPaint With {.Color = textColor, .IsAntialias = True, .TextSize = 13, .Typeface = typeface}
            Using boxPaint As New SKPaint With {.Color = boxColor, .IsAntialias = True, .IsStroke = False}
                Using borderPaint As New SKPaint With {.Color = If(darkMode, SKColors.DimGray, SKColors.LightGray), .IsAntialias = True, .IsStroke = True, .StrokeWidth = 1}

                    Dim heading = If(view = PlantSystemView.Focus, Localization.L10n.T("Plant system shown"), Localization.L10n.T("Plant systems"))
                    Dim labels = rows.Select(Function(x) x.DisplayCode & "  " & x.DisplayName).ToList()
                    Dim widest = Math.Max(textPaint.MeasureText(heading), labels.Max(Function(t) textPaint.MeasureText(t)) + 24)
                    Dim boxWidth = widest + 2 * pad
                    Dim boxHeight = pad + 16 + pad + rows.Count * rowHeight + pad - 4
                    Dim left = viewWidth / scale - margin - boxWidth
                    Dim top = viewHeight / scale - margin - boxHeight

                    canvas.Save()
                    canvas.ResetMatrix()
                    canvas.Scale(scale)

                    Dim box = New SKRect(left, top, left + boxWidth, top + boxHeight)
                    canvas.DrawRoundRect(box, 4, 4, boxPaint)
                    canvas.DrawRoundRect(box, 4, 4, borderPaint)
                    canvas.DrawText(heading, left + pad, top + pad + 13, textPaint)

                    Dim y = top + pad + 16 + pad
                    For i = 0 To rows.Count - 1
                        Using swatch As New SKPaint With {.Color = ParseColour(rows(i).DisplayColour), .IsAntialias = True, .IsStroke = False}
                            canvas.DrawRoundRect(New SKRect(left + pad, y + 2, left + pad + 16, y + 14), 2, 2, swatch)
                        End Using
                        canvas.DrawText(labels(i), left + pad + 24, y + 13, textPaint)
                        y += rowHeight
                    Next

                    canvas.Restore()

                End Using
            End Using
        End Using

    End Sub

End Class
