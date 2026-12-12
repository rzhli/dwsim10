//    The wizards of the New Dynamic Simulation and the AI Assistant cards of the welcome screen.
//    Copyright 2026 Daniel Wagner O. de Medeiros
//
//    This file is part of DWSIM.
//
//    DWSIM is free software: you can redistribute it and/or modify
//    it under the terms of the GNU General Public License as published by
//    the Free Software Foundation, either version 3 of the License, or
//    (at your option) any later version.
//
//    DWSIM is distributed in the hope that it will be useful,
//    but WITHOUT ANY WARRANTY; without even the implied warranty of
//    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//    GNU General Public License for more details.
//
//    You should have received a copy of the GNU General Public License
//    along with DWSIM.  If not, see <http://www.gnu.org/licenses/>.

using System;
using DWSIM.Interfaces;
using DWSIM.Localization;
using DWSIM.SharedClasses.Welcome;

namespace DWSIM.Automation.DynamicRunner
{
    /// <summary>
    /// The wizard of the New Dynamic Simulation card: the starting point (a converged steady-state simulation of
    /// the user, or a dynamic example), then a summary of what the dynamics wizard does. When the user clicks
    /// Finish, the interface opens the simulation and runs the dynamics wizard on it.
    /// </summary>
    public static class DynamicSimulationWizard
    {
        public const string ExampleValue = "example";

        public static WelcomeWizard Create(IWelcomeContext context)
        {
            var w = new WelcomeWizard { Title = L10n.T("New Dynamic Simulation") };
            var s1 = w.AddStep(L10n.T("Starting Point"), L10n.T("The dynamic model starts from a converged steady-state simulation. Choose yours, or start from a dynamic example."));
            var choice = WelcomeFlowsheetSource.Add(s1, context);
            choice.AddOption(ExampleValue, L10n.T("Start From a Dynamic Example"), L10n.T("The Examples and Cases page shows the dynamic examples. Open one and change it."), "examples");
            s1.Validate = () => WelcomeFlowsheetSource.Validate(w);

            var s2 = w.AddStep(L10n.T("Dynamic Setup"), L10n.T("When you click Finish, DWSIM opens the simulation and the dynamics wizard."));
            s2.IsVisible = () => !StartsFromExample(w);
            s2.Add(new WizardInfoField
            {
                Id = "summary",
                Content = () => string.Join(Environment.NewLine,
                    L10n.T("Simulation: {0}", WelcomeFlowsheetSource.Describe(w, context)),
                    L10n.T("The dynamics wizard scans the simulation and lists the changes that the dynamic model needs. It applies the changes that you select, and then it can run a short test of the integration.")),
            });
            return w;
        }

        public static bool StartsFromExample(WelcomeWizard w) => w.Choice(WelcomeFlowsheetSource.FieldId) == ExampleValue;
    }

    /// <summary>
    /// The wizard of the AI Assistant card: the description of the process, with a few examples. When the user
    /// clicks Finish, the interface creates an empty flowsheet and opens the assistant with the description in
    /// its message box, so that the user can send it as it is or change it first.
    /// </summary>
    public static class AssistantWizard
    {
        public const string DescriptionId = "description";

        /// <summary>The parameter of the assistant extension that carries the description (IExtender4.SetParameter).</summary>
        public const string PromptParameter = "prompt";

        public static WelcomeWizard Create()
        {
            var w = new WelcomeWizard { Title = L10n.T("Describe for the AI Assistant") };
            var s1 = w.AddStep(L10n.T("Your Process"), L10n.T("Describe the process in your own words. The assistant asks about anything that is missing, and then it builds the flowsheet."));
            var text = s1.Add(new WizardTextField
            {
                Id = DescriptionId, Label = L10n.T("What should the assistant build?"), Multiline = true,
                Placeholder = L10n.T("For example: a column that separates benzene and toluene at 1 atm"),
                Help = L10n.T("If you click an example, it replaces the text in the box. The AI provider and the model are chosen in the settings of the assistant."),
            });
            text.Examples.Add(L10n.T("A distillation column that separates benzene and toluene at 1 atm, with 99% benzene at the top"));
            text.Examples.Add(L10n.T("A propane refrigeration loop that cools a gas stream to -30 °C"));
            text.Examples.Add(L10n.T("A natural gas dehydration unit with triethylene glycol"));
            text.Examples.Add(L10n.T("A methanol synthesis loop with a recycle and a purge"));
            return w;
        }

        public static string Description(WelcomeWizard w) => (w.Text(DescriptionId) ?? "").Trim();
    }
}
