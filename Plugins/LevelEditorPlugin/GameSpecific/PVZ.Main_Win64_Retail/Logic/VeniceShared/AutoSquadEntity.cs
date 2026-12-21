using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AutoSquadEntityData")]
	public class AutoSquadEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AutoSquad";

		public AutoSquadEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

