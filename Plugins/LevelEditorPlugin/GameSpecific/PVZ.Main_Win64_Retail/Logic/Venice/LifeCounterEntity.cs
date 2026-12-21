using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "LifeCounterEntityData")]
	public class LifeCounterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "LifeCounter";

		public LifeCounterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

