using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "EventGateEntityData")]
	public class EventGateEntity : LogicEntity
	{
		protected readonly int Event_In = Frosty.Hash.Fnv1.HashString("In");
		protected readonly int Event_Open = Frosty.Hash.Fnv1.HashString("Open");
		protected readonly int Event_Close = Frosty.Hash.Fnv1.HashString("Close");
		protected readonly int Event_Out = Frosty.Hash.Fnv1.HashString("Out");

		public new dynamic Data => data;
		public override string DisplayName => "EventGate";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Events
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("In", Direction.In),
				new ConnectionDesc("Open", Direction.In),
				new ConnectionDesc("Close", Direction.In),
				new ConnectionDesc("Out", Direction.Out),
			};
		}
        public override IEnumerable<string> DebugRows
        {
			get
            {
				List<string> outDebugRows = new List<string>();
				outDebugRows.Add($"Gate: {((gateOpen) ? "Open" : "Closed")}");
				return outDebugRows;
            }
        }

        protected Event<InputEvent> inEvent;
		protected Event<InputEvent> openEvent;
		protected Event<InputEvent> closeEvent;
		protected Event<OutputEvent> outEvent;

		protected bool gateOpen;

		public EventGateEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			SetFlags(EntityFlags.HasLogic);
			inEvent = new Event<InputEvent>(this, Event_In);
			openEvent = new Event<InputEvent>(this, Event_Open);
			closeEvent = new Event<InputEvent>(this, Event_Close);
			outEvent = new Event<OutputEvent>(this, Event_Out);

			gateOpen = Data.Default;
		}

        public override void OnEvent(int eventHash)
        {
			if (eventHash == inEvent.NameHash)
			{
				if (gateOpen)
				{
					outEvent.Execute();
					return;
				}
			}
			else if (eventHash == openEvent.NameHash)
			{
				gateOpen = true;
				return;
			}
			else if (eventHash == closeEvent.NameHash)
			{
				gateOpen = false;
				return;
			}

            base.OnEvent(eventHash);
        }
    }
}

