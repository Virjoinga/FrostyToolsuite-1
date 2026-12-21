using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "HealerFilterEntityData")]
	public class HealerFilterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "HealerFilter";

		public HealerFilterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

