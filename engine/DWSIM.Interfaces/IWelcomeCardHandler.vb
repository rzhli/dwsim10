'    DWSIM - Welcome screen card interfaces
'    Copyright 2026 Daniel Wagner O. de Medeiros
'
'    This file is part of DWSIM.
'
'    DWSIM is free software: you can redistribute it and/or modify
'    it under the terms of the GNU General Public License as published by
'    the Free Software Foundation, either version 3 of the License, or
'    (at your option) any later version.
'
'    DWSIM is distributed in the hope that it will be useful,
'    but WITHOUT ANY WARRANTY; without even the implied warranty of
'    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
'    GNU General Public License for more details.
'
'    You should have received a copy of the GNU General Public License
'    along with DWSIM.  If not, see <http://www.gnu.org/licenses/>.

Imports System.Threading.Tasks

''' <summary>
''' Gives a card of the welcome screen ("What do you want to do?") its action in one interface. The
''' cards themselves (title, group, picture, level) are listed by the welcome catalog of DWSIM.SharedClasses,
''' and a handler is matched to its card by <see cref="CardId"/>. DWSIM finds the handlers in the loaded
''' assemblies (any public, non-abstract class with a constructor without parameters), so an extension
''' gives its card an action by shipping a handler. If a card of the Patreon Edition doesn't have a handler,
''' the welcome screen shows it with a note that it needs the DWSIM Patreon Edition.
''' </summary>
Public Interface IWelcomeCardHandler

    ''' <summary>The id of the card in the welcome catalog, for example "flare-network".</summary>
    ReadOnly Property CardId As String

    ''' <summary>True when the handler runs in the given interface ("classic" or "avalonia").</summary>
    Function Supports(host As String) As Boolean

    ''' <summary>
    ''' Runs the card: usually a short wizard that creates or opens a flowsheet through the context, sets it
    ''' up and opens the tool of the card. The welcome screen calls it on the thread of the interface.
    ''' </summary>
    Function RunAsync(context As IWelcomeContext) As Task

End Interface

''' <summary>What the interface that shows the welcome screen offers to a card handler.</summary>
Public Interface IWelcomeContext

    ''' <summary>"classic" or "avalonia".</summary>
    ReadOnly Property Host As String

    ''' <summary>The main window of the interface (a WinForms Form or an Avalonia Window), as the owner of the wizard.</summary>
    ReadOnly Property MainWindow As Object

    ''' <summary>The flowsheet the interface shows now, or Nothing when it doesn't show any.</summary>
    ReadOnly Property ActiveFlowsheet As IFlowsheet

    ''' <summary>Creates an empty flowsheet, shows it and returns it, without the simulation wizard. Returns Nothing if it fails.</summary>
    Function NewFlowsheetAsync() As Task(Of IFlowsheet)

    ''' <summary>Opens a simulation file, shows it and returns its flowsheet once it is loaded. Returns Nothing if it fails.</summary>
    Function OpenFlowsheetAsync(path As String) As Task(Of IFlowsheet)

    ''' <summary>Asks the user for a simulation file to open. Returns Nothing when the user cancels.</summary>
    Function PickSimulationFileAsync() As Task(Of String)

    ''' <summary>The simulation files the user opened last, newest first, that still exist.</summary>
    ReadOnly Property RecentFiles As IList(Of String)

    ''' <summary>
    ''' Shows a wizard over the main window, drawn with the controls of the interface. Returns True when the user
    ''' clicked Finish, and False when the user cancelled. The values stay in the fields of the wizard.
    ''' </summary>
    Function RunWizardAsync(wizard As WelcomeWizard) As Task(Of Boolean)

    ''' <summary>Shows a message over the main window and waits until the user closes it.</summary>
    Function ShowMessageAsync(text As String, isError As Boolean) As Task

    ''' <summary>Shows the Examples and Cases page of the welcome screen, filtered by a study type (see StudyType in DWSIM.SharedClasses), or by none when it is empty.</summary>
    Sub ShowExamples(study As String)

    ''' <summary>
    ''' Opens the dynamics wizard of the interface on a flowsheet that the context opened, and waits until the user
    ''' closes it, so that a card can prepare a steady-state simulation for dynamics before it goes on.
    ''' </summary>
    Function ShowDynamicsWizardAsync(flowsheet As IFlowsheet) As Task

End Interface
