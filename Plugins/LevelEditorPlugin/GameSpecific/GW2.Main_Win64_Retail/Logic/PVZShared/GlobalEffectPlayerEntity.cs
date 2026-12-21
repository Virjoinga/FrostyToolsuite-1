using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "GlobalEffectPlayerEntityData")]
	public class GlobalEffectPlayerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "GlobalEffectPlayer";

		public GlobalEffectPlayerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

