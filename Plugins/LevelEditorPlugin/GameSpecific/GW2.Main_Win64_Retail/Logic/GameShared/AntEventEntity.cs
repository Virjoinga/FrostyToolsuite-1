using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AntEventEntityData")]
	public class AntEventEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AntEvent";

		public AntEventEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

