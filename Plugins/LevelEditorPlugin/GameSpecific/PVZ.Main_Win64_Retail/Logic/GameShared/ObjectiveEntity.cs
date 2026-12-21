using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ObjectiveEntityData")]
	public class ObjectiveEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Objective";

		public ObjectiveEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

