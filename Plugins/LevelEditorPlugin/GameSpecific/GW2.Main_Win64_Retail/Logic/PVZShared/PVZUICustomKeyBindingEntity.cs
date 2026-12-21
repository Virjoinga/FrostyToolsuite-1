using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZUICustomKeyBindingEntityData")]
	public class PVZUICustomKeyBindingEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUICustomKeyBinding";

		public PVZUICustomKeyBindingEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

