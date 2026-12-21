using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "SelectEventEntityData")]
	public class SelectEventEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SelectEvent";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Events
		{
			get
			{
				List<ConnectionDesc> outEvents = new List<ConnectionDesc>();
				outEvents.Add(new ConnectionDesc("In", Direction.In));
				for (int i = 0; i < Data.Events.Count; i++)
				{
					outEvents.Add(new ConnectionDesc() { Name = Data.Events[i], Direction = Direction.Out });
				}
				return outEvents;
			}
		}
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("Selected", Direction.In)
			};
		}

		public SelectEventEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

