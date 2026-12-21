using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "EventIfSwitchEntityData")]
	public class EventIfSwitchEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "EventIfSwitch";

		public EventIfSwitchEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

