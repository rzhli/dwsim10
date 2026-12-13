using System;
using System.Collections.Generic;
using System.Linq;
using DWSIM.SharedClasses.PlantSystems;

namespace DWSIM.Automation.FluentAPI
{
    public sealed partial class Flowsheet
    {
        /// <summary>
        /// The systems of the plant: the main process and the auxiliary systems (relief, drainage, effluent
        /// treatment, utilities), and which objects belong to each one.
        /// </summary>
        public FlowsheetSystems Systems => new FlowsheetSystems(this);
    }

    /// <summary>
    /// The systems of the plant, saved with the flowsheet. Each call reads them from the flowsheet and saves its
    /// change back, so a script and the user see the same systems.
    /// </summary>
    public sealed class FlowsheetSystems
    {
        private readonly Flowsheet owner;

        internal FlowsheetSystems(Flowsheet owner) { this.owner = owner; }

        private PlantSystemSet Load() => PlantSystemSet.Load(owner.Inner);

        private void Save(PlantSystemSet set) => PlantSystemSet.Save(owner.Inner, set);

        /// <summary>The systems, with the main process first.</summary>
        public IReadOnlyList<PlantSystem> All => Load().Systems;

        /// <summary>The plant areas or units the user named.</summary>
        public IReadOnlyList<string> Areas => Load().Areas;

        /// <summary>The system with this id, or null.</summary>
        public PlantSystem Get(string id) => Load().Find(id);

        /// <summary>Adds a system of this kind and gives it (a name and code left empty take the kind's defaults).</summary>
        public PlantSystem Add(PlantSystemKind kind, string name = "", string code = "")
        {
            var set = Load();
            var s = set.Add(kind, name, code);
            Save(set);
            return s;
        }

        /// <summary>The first system of this kind, added when the plant doesn't have one.</summary>
        public PlantSystem Ensure(PlantSystemKind kind)
        {
            var set = Load();
            var s = set.Ensure(kind);
            Save(set);
            return s;
        }

        /// <summary>Changes the name, code or colour (#RRGGBB) of a system; a null leaves it as it is, an empty string goes back to the default.</summary>
        public FlowsheetSystems Edit(string id, string name = null, string code = null, string colour = null)
        {
            var set = Load();
            var s = set.Find(id) ?? throw new ArgumentException("The plant doesn't have a system with the id " + id + ".");
            if (name != null) s.Name = name;
            if (code != null) s.Code = code;
            if (colour != null) s.Colour = colour;
            Save(set);
            return this;
        }

        /// <summary>How the flowsheet and the 3D window show the systems: off, coloured, or one system (by id) with the others faded.</summary>
        public FlowsheetSystems SetView(PlantSystemView view, string focus = "")
        {
            var set = Load();
            if (view == PlantSystemView.Focus && set.Find(focus) == null)
                throw new System.ArgumentException("The plant doesn't have a system with the id " + focus + ".");
            set.View = view;
            set.Focus = view == PlantSystemView.Focus ? focus : "";
            Save(set);
            return this;
        }

        /// <summary>How the flowsheet and the 3D window show the systems.</summary>
        public PlantSystemView View => Load().View;

        /// <summary>Removes a system; its objects go back to the main process.</summary>
        public bool Remove(string id)
        {
            var set = Load();
            var done = set.Remove(owner.Inner, id);
            Save(set);
            return done;
        }

        /// <summary>Puts objects (by tag or name) in a system. Gives the number of objects found.</summary>
        public int Assign(string id, params string[] objects)
        {
            var set = Load();
            var n = set.Assign(owner.Inner, objects, id);
            Save(set);
            return n;
        }

        /// <summary>Sets the area or unit of objects (by tag or name). Gives the number of objects found.</summary>
        public int SetArea(string area, params string[] objects)
        {
            var set = Load();
            var n = set.SetArea(owner.Inner, objects, area);
            Save(set);
            return n;
        }

        /// <summary>The id of the system an object (by tag or name) belongs to.</summary>
        public string SystemOf(string obj)
        {
            var o = PlantSystemSet.FindObject(owner.Inner, obj) ?? throw new ArgumentException("The flowsheet doesn't have an object " + obj + ".");
            return Load().SystemIdOf(o.GraphicObject);
        }

        /// <summary>The tags of the objects of a system.</summary>
        public IReadOnlyList<string> Members(string id) =>
            Load().Members(owner.Inner, id).Select(o => o.GraphicObject.Tag).ToList();

        /// <summary>
        /// Saves a system as a simulation of its own (.dwxmz, or plain XML for another extension): its objects and the
        /// streams that cross its boundary, with their conditions. Gives the number of objects saved.
        /// </summary>
        public int SaveSystem(string id, string path) => PlantSystemExport.ToFile(owner.Inner, id, path);

        /// <summary>What DWSIM proposes for the objects it recognises that are still in the main process. Nothing changes until <see cref="ApplyProposals"/>.</summary>
        public IReadOnlyList<PlantSystemProposal> Propose() => Load().Propose(owner.Inner);

        /// <summary>Applies the proposals (all of them when null), adding the systems they need. Gives the number of objects that changed.</summary>
        public int ApplyProposals(IEnumerable<PlantSystemProposal> proposals = null)
        {
            var set = Load();
            var n = set.Apply(owner.Inner, proposals ?? set.Propose(owner.Inner));
            Save(set);
            return n;
        }
    }
}
